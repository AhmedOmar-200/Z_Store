using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Product;

namespace Z_Store.Infrastructure.Data.E_Product
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.CategoryId).IsRequired();

            entity.Property(a => a.Price).IsRequired().HasPrecision(18,4);
            entity.Property(a => a.Offer).HasPrecision(18, 4);

            entity.Property(a => a.Description).HasMaxLength(1000);

            entity.Property(a => a.InventoryQuantity).IsRequired();
            entity.Property(a => a.StoreQuantity).IsRequired();
            #endregion

            #region Relationships
            entity.HasOne(a => a.Category)
                .WithMany(a => a.Products)
                    .HasForeignKey(a => a.CategoryId)
                        .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CarModel)
                    .WithMany(a => a.Products)
                        .HasForeignKey(a => a.CarModelId)
                            .OnDelete(DeleteBehavior.SetNull);
            #endregion
        }
    }
}
