using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Car;

namespace Z_Store.Infrastructure.Data.E_Car
{
    public class CarModelConfiguration : IEntityTypeConfiguration<CarModel>
    {
        public void Configure(EntityTypeBuilder<CarModel> entity)
        {
            #region Properties
            entity.HasKey(x => x.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
            entity.Property(a => a.CarId).IsRequired();
            #endregion

            #region Relationships
            entity.HasOne(x => x.Car)
                .WithMany(a => a.CarModels)
                    .HasForeignKey(a => a.CarId)
                        .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
