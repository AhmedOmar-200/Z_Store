using Z_Store.Core.Common.Entities;
using Z_Store.Core.Entities.E_Car;

namespace Z_Store.Core.Entities.E_Engine
{
    public class Engine : BaseEntity
    {
        public Engine()
        {
            ModelYears = new HashSet<ModelYear>();
            EngineUnits = new HashSet<EngineUnit>();
        }

        public string EngineCode { get; set; } = string.Empty;
        public string EngineName { get; set; } = string.Empty;

        public string? Brand { get; set; }

        public int EngineCapacity { get; set; }

        public int InventoryQuantity { get; set; }
        public int StoreQuantity { get; set; }

        public string? Notes { get; set; }

        public Guid FuelId { get; set; }
        public virtual Fuel? Fuel { get; set; }

        public virtual ICollection<ModelYear> ModelYears { get; set; }
        public virtual ICollection<EngineUnit> EngineUnits { get; set; }
    }
}
