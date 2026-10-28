using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Car
{
    public class ModelYear : BaseEntity
    {
        public int Year { get; set; }

        public Guid CarModelId { get; set; }
        public virtual CarModel? CarModel { get; set; }
    }
}
