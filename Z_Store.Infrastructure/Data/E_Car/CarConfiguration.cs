using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Car;

namespace Z_Store.Infrastructure.Data.E_Car
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> entity)
        {
            #region Properties
            entity.HasKey(x => x.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Description).HasMaxLength(500);
            #endregion
        }
    }
}
