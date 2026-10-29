using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Payment;

namespace Z_Store.Core.Entities.E_Order
{
    public class Order : BaseEntity
    {
        public Order()
        {
            OrderItems = new HashSet<OrderItem>();
        }

        public decimal TotalPrice { get; set; }
        public decimal? Discount { get; set; }

        public virtual Payment? Payment { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
