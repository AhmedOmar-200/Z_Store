using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Payment
{
    public class PaymentMethod : BaseEntity
    {
        public PaymentMethod()
        {
            PaymentMethods = new HashSet<PaymentMethod>();
        }

        public string Name { get; set; }
        public string? Image { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<PaymentMethod> PaymentMethods { get; set; }
    }
}
