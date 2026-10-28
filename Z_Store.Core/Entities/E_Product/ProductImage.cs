using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Product
{
    public class ProductImage : BaseEntity
    {
        public string? Image { get; set; }     
        public bool IsMain { get; set; }
        public bool Visible { get; set; }

        public Guid ProductId { get; set; }
        public virtual Product? Product { get; set; }
    }
}
