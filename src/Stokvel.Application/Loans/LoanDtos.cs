using Stokvel.Domain.Enums;

namespace Stokvel.Application.Loans;

public record LoanListItemDto(
    Guid Id,
    string BorrowerName,
    string OwnerName,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalPayable,
    DateOnly ReturnDate,
    LoanStatus Status,
    string ApprovalSummary);

public record LoanUpsertDto(
    Guid? Id,
    string BorrowerFullName,
    string? BorrowerPhoneNumber,
    string? BorrowerIdNumber,
    decimal PrincipalAmount,
    DateOnly ReturnDate);
