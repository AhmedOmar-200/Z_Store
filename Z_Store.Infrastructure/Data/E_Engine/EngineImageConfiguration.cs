using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Engine;

namespace Z_Store.Infrastructure.Data.E_Engine
{
    public class EngineImageConfiguration : IEntityTypeConfiguration<EngineImage>
    {
        public void Configure(EntityTypeBuilder<EngineImage> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.IsMain).HasDefaultValue(false);
            entity.Property(a => a.Visible).HasDefaultValue(true);

            entity.Property(a => a.EngineUnitId).IsRequired();

            entity.HasIndex(a => a.EngineUnitId)
                .IsUnique()
                .HasFilter("[IsMain] = 1");
            #endregion

            #region Relationships
            entity.HasOne(a => a.EngineUnit)
                .WithMany(a => a.Images)
                    .HasForeignKey(a => a.EngineUnitId)
                        .OnDelete(DeleteBehavior.Cascade);
            #endregion        
        }
    }
}
