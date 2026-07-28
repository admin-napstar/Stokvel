using Stokvel.Domain.Common;

namespace Stokvel.Domain.Entities;

public class OwnerPaymentApproval : BaseEntity
{
    public Guid LoanId { get; set; }
    public Loan Loan { get; set; } = default!;

    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public bool Approved { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
}
