using Microsoft.EntityFrameworkCore;
using Stokvel.Application.Abstractions;
using Stokvel.Domain.Entities;
using Stokvel.Domain.Enums;

namespace Stokvel.Application.Loans;

public class LoanService : ILoanService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IOwnerDirectory _ownerDirectory;

    public LoanService(IApplicationDbContext db, ICurrentUserService currentUser, IOwnerDirectory ownerDirectory)
    {
        _db = db;
        _currentUser = currentUser;
        _ownerDirectory = ownerDirectory;
    }

    public async Task<IReadOnlyList<LoanListItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Loans
            .Include(x => x.Borrower)
            .Include(x => x.PaymentApprovals)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new LoanListItemDto(
                x.Id,
                x.Borrower.FullName,
                x.OwnerName,
                x.PrincipalAmount,
                x.InterestAmount,
                x.TotalPayable,
                x.ReturnDate,
                x.Status,
                x.PaymentApprovals.Count == 0
                    ? "No payment captured"
                    : $"{x.PaymentApprovals.Count(a => a.Approved)}/{x.PaymentApprovals.Count} owners approved"))
            .ToListAsync(ct);
    }

    public async Task<LoanUpsertDto?> GetForEditAsync(Guid id, CancellationToken ct = default)
    {
        var loan = await _db.Loans.Include(x => x.Borrower).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (loan is null) return null;

        return new LoanUpsertDto(loan.Id, loan.Borrower.FullName, loan.Borrower.PhoneNumber, loan.Borrower.IdNumber, loan.PrincipalAmount, loan.ReturnDate);
    }

    public async Task<Guid> CreateAsync(LoanUpsertDto dto, CancellationToken ct = default)
    {
        Validate(dto);

        var borrower = await FindOrCreateBorrower(dto, ct);
        var loan = new Loan
        {
            Borrower = borrower,
            OwnerId = _currentUser.UserId,
            OwnerName = _currentUser.UserName,
            PrincipalAmount = dto.PrincipalAmount,
            InterestRate = 0.30m,
            ReturnDate = dto.ReturnDate,
            CreatedBy = _currentUser.UserName
        };

        _db.Loans.Add(loan);
        await _db.SaveChangesAsync(ct);
        return loan.Id;
    }

    public async Task UpdateAsync(LoanUpsertDto dto, CancellationToken ct = default)
    {
        if (dto.Id is null) throw new ArgumentException("Loan id is required.");
        Validate(dto);

        var loan = await _db.Loans.Include(x => x.Borrower).FirstOrDefaultAsync(x => x.Id == dto.Id.Value, ct)
            ?? throw new InvalidOperationException("Loan was not found.");

        if (loan.Status == LoanStatus.Paid) throw new InvalidOperationException("Paid loans cannot be edited.");

        loan.Borrower.FullName = dto.BorrowerFullName.Trim();
        loan.Borrower.PhoneNumber = dto.BorrowerPhoneNumber;
        loan.Borrower.IdNumber = dto.BorrowerIdNumber;
        loan.PrincipalAmount = dto.PrincipalAmount;
        loan.ReturnDate = dto.ReturnDate;
        loan.UpdatedAtUtc = DateTime.UtcNow;
        loan.UpdatedBy = _currentUser.UserName;
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var loan = await _db.Loans.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("Loan was not found.");
        if (loan.Status == LoanStatus.Paid) throw new InvalidOperationException("Paid loans cannot be deleted.");
        _db.Loans.Remove(loan);
        await _db.SaveChangesAsync(ct);
    }

    public async Task CapturePaymentAsync(Guid id, string? notes, CancellationToken ct = default)
    {
        var loan = await _db.Loans
            .Include(x => x.PaymentApprovals)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (loan is null)
            throw new InvalidOperationException("Loan was not found.");

        if (loan.Status == LoanStatus.Paid)
            return;

        var owners = await _ownerDirectory.GetAllOwnersAsync(ct);

        if (owners.Count == 0)
            throw new InvalidOperationException("No owners exist. Add users to the Owner role first.");

        loan.Status = LoanStatus.PaymentPendingApproval;
        loan.PaymentCapturedAtUtc = DateTime.UtcNow;
        loan.PaymentCapturedByOwnerId = _currentUser.UserId;
        loan.PaymentNotes = notes;
        loan.UpdatedAtUtc = DateTime.UtcNow;
        loan.UpdatedBy = _currentUser.UserName;

        foreach (var owner in owners)
        {
            var approvalAlreadyExists = loan.PaymentApprovals
                .Any(a => a.OwnerId == owner.Id);

            if (!approvalAlreadyExists)
            {
                var approval = new OwnerPaymentApproval
                {
                    LoanId = loan.Id,
                    OwnerId = owner.Id,
                    OwnerName = owner.Name,
                    Approved = false,
                    CreatedBy = _currentUser.UserName,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _db.OwnerPaymentApprovals.Add(approval);
            }
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task ApprovePaymentAsync(Guid id, CancellationToken ct = default)
    {
        var loan = await _db.Loans.Include(x => x.PaymentApprovals).FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("Loan was not found.");

        if (loan.Status != LoanStatus.PaymentPendingApproval)
            throw new InvalidOperationException("Payment must be captured before approval.");

        var approval = loan.PaymentApprovals.FirstOrDefault(x => x.OwnerId == _currentUser.UserId)
            ?? throw new InvalidOperationException("Current user is not listed as an owner approver.");

        approval.Approved = true;
        approval.ApprovedAtUtc = DateTime.UtcNow;
        approval.UpdatedBy = _currentUser.UserName;
        approval.UpdatedAtUtc = DateTime.UtcNow;

        if (loan.PaymentApprovals.All(x => x.Approved))
        {
            loan.Status = LoanStatus.Paid;
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task<Borrower> FindOrCreateBorrower(LoanUpsertDto dto, CancellationToken ct)
    {
        Borrower? borrower = null;
        if (!string.IsNullOrWhiteSpace(dto.BorrowerIdNumber))
        {
            borrower = await _db.Borrowers.FirstOrDefaultAsync(x => x.IdNumber == dto.BorrowerIdNumber, ct);
        }

        borrower ??= new Borrower
        {
            FullName = dto.BorrowerFullName.Trim(),
            PhoneNumber = dto.BorrowerPhoneNumber,
            IdNumber = dto.BorrowerIdNumber,
            CreatedBy = _currentUser.UserName
        };

        if (borrower.Id == Guid.Empty) _db.Borrowers.Add(borrower);
        return borrower;
    }

    private static void Validate(LoanUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.BorrowerFullName)) throw new ArgumentException("Borrower full name is required.");
        if (dto.PrincipalAmount <= 0) throw new ArgumentException("Borrowed amount must be greater than zero.");
        if (dto.ReturnDate < DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentException("Return date cannot be in the past.");
    }
}
