using Stokvel.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stokvel.Domain.Entities
{
    public class Contribution : BaseEntity
    {
        public Guid OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public decimal ContributionAmount { get; set; }
        public decimal ContributionTotal {  get; set; }
        public ICollection<OwnerPaymentApproval> PaymentApprovals { get; set; } = new List<OwnerPaymentApproval>();
    }
}
