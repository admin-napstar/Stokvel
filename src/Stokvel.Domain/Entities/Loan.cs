using Stokvel.Domain.Common;
using Stokvel.Domain.Enums;

namespace Stokvel.Domain.Entities;

public class Loan : BaseEntity
{
    public Guid BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = default!;

    // Identity user id of the owner who gave the cash.
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;

    public decimal PrincipalAmount { get; set; }
    public decimal InterestRate { get; set; } = 0.30m;
    public decimal InterestAmount => Math.Round(PrincipalAmount * InterestRate, 2);
    public decimal TotalPayable => PrincipalAmount + InterestAmount;

    public DateOnly DateGiven { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly ReturnDate { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    public DateTime? PaymentCapturedAtUtc { get; set; }
    public string? PaymentCapturedByOwnerId { get; set; }
    public string? PaymentNotes { get; set; }

    public ICollection<OwnerPaymentApproval> PaymentApprovals { get; set; } = new List<OwnerPaymentApproval>();
}
