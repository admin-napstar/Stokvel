using Stokvel.Application.Abstractions;

namespace Stokvel.Application.Contributions
{
    public class CreateContributionDto
    {
        public Guid OwnerId { get; set; }

        public decimal ContributionAmount { get; set; }
    }
    public class CreateContributionViewModel
    {
        public CreateContributionDto Contribution { get; set; } = new();

        public IReadOnlyList<OwnerUser> Owners { get; set; }
            = Array.Empty<OwnerUser>();
    }
}
