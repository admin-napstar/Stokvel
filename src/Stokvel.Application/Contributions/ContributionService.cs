using Microsoft.EntityFrameworkCore;
using Stokvel.Application.Abstractions;
using Stokvel.Domain.Entities;
using Stokvel.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stokvel.Application.Contributions
{
    public class ContributionService : IContributionService
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUserService _currentUser;
        private readonly IOwnerDirectory _ownerDirectory;

        public ContributionService(IApplicationDbContext db, ICurrentUserService currentUser, IOwnerDirectory ownerDirectory)
        {
            _db = db;
            _currentUser = currentUser;
            _ownerDirectory = ownerDirectory;
        }
        public async Task AddContributionAsync(CreateContributionDto dto)
        {
            var owners = await _ownerDirectory.GetAllOwnersAsync();

            var owner = owners.FirstOrDefault(o =>
                Guid.TryParse(o.Id, out var id) &&
                id == dto.OwnerId);

            if (owner == null)
                throw new InvalidOperationException("Owner not found.");

            var contribution = new Contribution
            {
                OwnerId = dto.OwnerId,
                OwnerName = owner.Name,
                ContributionAmount = dto.ContributionAmount
            };

            _db.Contributions.Add(contribution);

            await _db.SaveChangesAsync();
        }

        public async Task<List<ContributionDto>> GetAllAsync()
        {
            return await _db.Contributions.OrderBy(c => c.OwnerName).Select(c => new ContributionDto {
                OwnerId = c.OwnerId,
                OwnerName = c.OwnerName,
                ContributionAmount = c.ContributionAmount
            }).ToListAsync();
        }

        public async Task<decimal> GetContributionTotalAsync()
        {
            var contributions = await _db.Contributions
                .Select(c => c.ContributionAmount)
                .ToListAsync();

            var loans = await _db.Loans
                .Select(l => new
                {
                    l.TotalPayable,
                    l.Status
                })
                .ToListAsync();

            var contributionTotal = contributions.Sum();

            var payableTotal = loans.Sum(l =>
                l.Status == LoanStatus.Paid
                    ? l.TotalPayable
                    : -l.TotalPayable);

            return contributionTotal + payableTotal;
        }

        public async Task<decimal> GetMonthlyTotalAsync(int year, int month)
        {
            var contributions = await  _db.Contributions
                .Where(c => c.CreatedAtUtc.Year == year &&
                            c.CreatedAtUtc.Month == month)
                .Select(c => c.ContributionAmount)
                .ToListAsync();

            return contributions.Sum();
        }

        public async Task<List<ContributionDto>> GetByMonthAsync(int year, int month)
        {
            return await _db.Contributions
                .Where(c => c.CreatedAtUtc.Year == year &&
                            c.CreatedAtUtc.Month == month)
                .OrderBy(c => c.CreatedAtUtc)
                .Select(c => new ContributionDto
                {
                    OwnerId = c.OwnerId,
                    OwnerName = c.OwnerName,
                    ContributionAmount = c.ContributionAmount,
                    CreatedAtUtc = c.CreatedAtUtc
                })
                .ToListAsync();
        }

        public async Task<List<ContributionDto>> GetByOwnerAsync(Guid ownerId)
        {
            return await _db.Contributions
                .Where(c => c.OwnerId == ownerId)
                .OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new ContributionDto
                {
                    OwnerId = c.OwnerId,
                    OwnerName = c.OwnerName,
                    ContributionAmount = c.ContributionAmount,
                    CreatedAtUtc = c.CreatedAtUtc
                })
                .ToListAsync();
        }
        public async Task<decimal> GetOwnerTotalAsync(Guid ownerId)
        {
            var contributions = await _db.Contributions
                .Where(c => c.OwnerId == ownerId)
                .Select(c => c.ContributionAmount)
                .ToListAsync();

            return contributions.Sum();
        }
        public async Task<List<OwnerContributionTotalDto>> GetOwnerTotalsAsync()
        {
            return await _db.Contributions
                .GroupBy(c => new
                {
                    c.OwnerId,
                    c.OwnerName
                })
                .Select(g => new OwnerContributionTotalDto
                {
                    OwnerId = g.Key.OwnerId,
                    OwnerName = g.Key.OwnerName,
                    TotalContribution = g.Sum(x => x.ContributionAmount)
                })
                .OrderBy(x => x.OwnerName)
                .ToListAsync();
        }
        public async Task<List<ContributionDto>> GetByOwnerAndMonthAsync(Guid ownerId, int year, int month)
        {
            return await _db.Contributions
                .Where(c =>
                    c.OwnerId == ownerId &&
                    c.CreatedAtUtc.Year == year &&
                    c.CreatedAtUtc.Month == month)
                .OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new ContributionDto
                {
                    OwnerId = c.OwnerId,
                    OwnerName = c.OwnerName,
                    ContributionAmount = c.ContributionAmount,
                    CreatedAtUtc = c.CreatedAtUtc
                })
                .ToListAsync();
        }
    }
}
