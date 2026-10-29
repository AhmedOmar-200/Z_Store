using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Engine;
using Z_Store.Core.Enums.E_Engine;

namespace Z_Store.Infrastructure.Data.E_Engine
{
    public class EngineUnitConfiguration : IEntityTypeConfiguration<EngineUnit>
    {
        public void Configure(EntityTypeBuilder<EngineUnit> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.SellingPrice).IsRequired().HasPrecision(18, 4);
            entity.Property(a => a.PurchasePrice).IsRequired().HasPrecision(18, 4);
            entity.Property(a => a.Discount).HasPrecision(18, 4);

            entity.Property(a => a.EngineId).IsRequired();
            entity.Property(a => a.SerialNumber).IsRequired().HasMaxLength(100);
            entity.Property(a => a.EngineState).IsRequired().HasDefaultValue(EngineState.New).HasSentinel(0);
            entity.Property(a => a.InventoryStatus).IsRequired().HasDefaultValue(InventoryStatus.Available).HasSentinel(0);
            #endregion

            #region Relationships
            entity.HasOne(a => a.Engine)
                .WithMany(a => a.EngineUnits)
                    .HasForeignKey(a => a.EngineId)
                        .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
