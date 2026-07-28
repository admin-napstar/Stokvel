using Microsoft.EntityFrameworkCore;
using Stokvel.Domain.Entities;

namespace Stokvel.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Borrower> Borrowers { get; }
    DbSet<Loan> Loans { get; }
    DbSet<OwnerPaymentApproval> OwnerPaymentApprovals { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
