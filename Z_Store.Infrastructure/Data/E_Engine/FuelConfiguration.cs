using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Common.Enums;
using Z_Store.Core.Entities.E_Engine;

namespace Z_Store.Infrastructure.Data.E_Engine
{
    public class FuelConfiguration : IEntityTypeConfiguration<Fuel>
    {
        public void Configure(EntityTypeBuilder<Fuel> entity)
        {
            #region Properties
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CurrentState).IsRequired().HasDefaultValue(CurrentState.Active).HasSentinel(0);

            entity.Property(a => a.FuelType).IsRequired();
            entity.Property(a => a.Name).HasMaxLength(150);
            entity.Property(a => a.Name).HasMaxLength(500);
            #endregion        
        }
    }
}
