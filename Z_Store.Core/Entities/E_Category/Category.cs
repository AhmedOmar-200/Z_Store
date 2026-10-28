using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Product;

namespace Z_Store.Core.Entities.E_Category
{
    public class Category : BaseEntity
    {
        public Category()
        {
            Products = new HashSet<Product>();
        }

        public string Name { get; set; }
        public string? Description { get; set; } = string.Empty;

        public virtual ICollection<Product> Products { get; set; }
    }
}
