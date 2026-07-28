using Stokvel.Domain.Common;

namespace Stokvel.Domain.Entities;

public class Borrower : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? IdNumber { get; set; }
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
