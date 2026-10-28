using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Product;

namespace Z_Store.Infrastructure.Data.E_Product
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.IsMain).HasDefaultValue(false);
            entity.Property(a => a.Visible).HasDefaultValue(true);

            entity.Property(a => a.ProductId).IsRequired();

            entity.HasIndex(a => a.ProductId)
                .IsUnique()
                .HasFilter("[IsMain] = 1");
            #endregion

            #region Relationships
            entity.HasOne(a => a.Product)
                .WithMany(a => a.Images)
                    .HasForeignKey(a => a.ProductId)
                        .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
