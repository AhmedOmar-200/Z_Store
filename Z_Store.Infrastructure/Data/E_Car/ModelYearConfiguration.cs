using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Car;

namespace Z_Store.Infrastructure.Data.E_Car
{
    public class ModelYearConfiguration : IEntityTypeConfiguration<ModelYear>
    {
        public void Configure(EntityTypeBuilder<ModelYear> entity)
        {
            #region Properties
            entity.HasKey(x => x.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.Year).IsRequired();
            #endregion

            #region Relationships
            entity.HasOne(a => a.CarModel)
                .WithMany(a => a.ModelYears)
                    .HasForeignKey(a => a.CarModelId)
                        .OnDelete(DeleteBehavior.Cascade);
            #endregion 
        }
    }
}
