namespace Stokvel.Application.Contributions
{
    public class OwnerContributionTotalDto
    {
        public Guid OwnerId { get; set; }

        public string OwnerName { get; set; } = string.Empty;

        public decimal TotalContribution { get; set; }
    }
}
