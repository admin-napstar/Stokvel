using Stokvel.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stokvel.Application.Contributions
{
    public class ContributionDto : BaseEntity
    {
        public Guid OwnerId { get; set; }

        public string OwnerName { get; set; }

        public decimal ContributionAmount { get; set; }

        public decimal ContributionTotal { get; set; }
    }
}
