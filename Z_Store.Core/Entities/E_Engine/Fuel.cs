using Z_Store.Core.Common.Entities;
using Z_Store.Core.Enums.E_Engine;

namespace Z_Store.Core.Entities.E_Engine
{
    public class Fuel : BaseEntity
    {
        public Fuel()
        {
            Engines = new HashSet<Engine>();
        }

        public string? Name { get; set; }
        public string? Notes { get; set; }
        public FuelType FuelType { get; set; }
        public int? PetrolNumber { get; set; }

        public virtual ICollection<Engine> Engines { get; set; }
    }
}
