using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Invoice;
using Z_Store.Core.Entities.E_Order;

namespace Z_Store.Core.Entities.E_Payment
{
    public class Payment : BaseEntity
    {
        public decimal TotalPrice { get; set; }
        public decimal? Offer { get; set; }

        public Guid OrderId { get; set; }
        public virtual Order? Order { get; set; }

        public Guid PaymentMethodId { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }

        public virtual Invoice? Invoice { get; set; }
    }
}
