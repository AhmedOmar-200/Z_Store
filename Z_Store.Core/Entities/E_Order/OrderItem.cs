using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Order
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public virtual Order? Order { get; set; }
    }
}
