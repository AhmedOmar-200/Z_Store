using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Car;
using Z_Store.Core.Entities.E_Category;

namespace Z_Store.Core.Entities.E_Product
{
    public class Product : BaseEntity
    {
        public Product()
        {
            Images = new HashSet<ProductImage>();
        }

        public string Name  { get; set; }
        public string? Description { get; set; } = string.Empty;

        public int InventoryQuantity { get; set; }
        public int StoreQuantity { get; set; }

        public decimal Price { get; set; }
        public decimal? Discount { get; set; }


        public Guid CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        public Guid? CarModelId { get; set; }
        public virtual CarModel? CarModel { get; set; }

        public virtual ICollection<ProductImage> Images { get; set; }
    }
}
