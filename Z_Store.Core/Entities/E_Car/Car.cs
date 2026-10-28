using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Car
{
    public class Car : BaseEntity
    {
        public Car()
        {
            CarModels = new HashSet<CarModel>();
        }
            
        public string Name { get; set; }
        public string? Description { get; set; } = string.Empty;

        public virtual ICollection<CarModel> CarModels { get; set; }
    }
}
