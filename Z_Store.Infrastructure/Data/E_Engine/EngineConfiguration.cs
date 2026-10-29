using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Engine;

namespace Z_Store.Infrastructure.Data.E_Engine
{
    public class EngineConfiguration : IEntityTypeConfiguration<Engine>
    {
        public void Configure(EntityTypeBuilder<Engine> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.Brand).HasMaxLength(200);
            entity.Property(a => a.EngineName).IsRequired().HasMaxLength(500);
            entity.Property(a => a.EngineCode).IsRequired().HasMaxLength(50);


            entity.Property(a => a.InventoryQuantity).IsRequired();
            entity.Property(a => a.StoreQuantity).IsRequired();

            entity.Property(a => a.EngineCapacity).IsRequired().HasPrecision(18, 4);
            entity.Property(a => a.FuelId).IsRequired();

            entity.Property(a => a.Notes).HasMaxLength(1000);

            entity.Property(a => a.InventoryQuantity).IsRequired();
            entity.Property(a => a.StoreQuantity).IsRequired();
            #endregion

            #region Relatioships
            entity.HasOne(a => a.Fuel)
                .WithMany(a => a.Engines)
                    .HasForeignKey(a => a.FuelId)
                        .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
