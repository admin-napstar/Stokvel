using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stokvel.Application.Contributions
{
    public interface IContributionService
    {
        Task<List<ContributionDto>> GetAllAsync();

        Task AddContributionAsync(CreateContributionDto dto);

        Task<decimal> GetContributionTotalAsync();
        Task<List<OwnerContributionTotalDto>> GetOwnerTotalsAsync();

        Task<List<ContributionDto>> GetByOwnerAsync(Guid ownerId);

        Task<List<ContributionDto>> GetByMonthAsync(int year, int month);
        Task<decimal> GetOwnerTotalAsync(Guid ownerId);

        Task<decimal> GetMonthlyTotalAsync(int year, int month);
        Task<List<ContributionDto>> GetByOwnerAndMonthAsync(Guid ownerId, int year, int month);
        //Task<List<OwnerOptionDto>> GetOwnersAsync();
    }
}
