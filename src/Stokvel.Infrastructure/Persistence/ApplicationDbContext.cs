using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stokvel.Application.Abstractions;
using Stokvel.Domain.Entities;
using Stokvel.Infrastructure.Identity;

namespace Stokvel.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<OwnerPaymentApproval> OwnerPaymentApprovals => Set<OwnerPaymentApproval>();
    public DbSet<Contribution> Contributions => Set<Contribution>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Borrower>(b =>
        {
            b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            b.Property(x => x.PhoneNumber).HasMaxLength(30);
            b.Property(x => x.IdNumber).HasMaxLength(30);
            b.HasIndex(x => x.IdNumber);
        });

        builder.Entity<Loan>(b =>
        {
            b.Property(x => x.OwnerId).HasMaxLength(450).IsRequired();
            b.Property(x => x.OwnerName).HasMaxLength(150).IsRequired();
            b.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
            b.Property(x => x.InterestRate).HasPrecision(5, 2).HasDefaultValue(0.30m);
            b.Property(x => x.PaymentNotes).HasMaxLength(500);
            b.HasOne(x => x.Borrower).WithMany(x => x.Loans).HasForeignKey(x => x.BorrowerId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<OwnerPaymentApproval>(b =>
        {
            b.Property(x => x.OwnerId).HasMaxLength(450).IsRequired();
            b.Property(x => x.OwnerName).HasMaxLength(150).IsRequired();
            b.HasIndex(x => new { x.LoanId, x.OwnerId }).IsUnique();
            b.HasOne(x => x.Loan).WithMany(x => x.PaymentApprovals).HasForeignKey(x => x.LoanId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
