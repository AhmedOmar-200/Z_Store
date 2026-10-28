using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z_Store.Core.Entities.E_Engine;

namespace Z_Store.Infrastructure.Data.E_Engine
{
    public class EngineUnitConfiguration : IEntityTypeConfiguration<EngineUnit>
    {
        public void Configure(EntityTypeBuilder<EngineUnit> builder)
        {
            throw new NotImplementedException();
        }
    }
}
