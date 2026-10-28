using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Product;

namespace Z_Store.Core.Entities.E_Car
{
    public class CarModel : BaseEntity
    {
        public CarModel()
        {
            ModelYears = new HashSet<ModelYear>();
            Products = new HashSet<Product>();
        }

        public string Name { get; set; }

        public Guid CarId { get; set; }
        public virtual Car? Car { get; set; }

        public virtual ICollection<ModelYear> ModelYears { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
