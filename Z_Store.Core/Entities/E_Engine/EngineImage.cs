using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Engine
{
    public class EngineImage : BaseEntity
    {
        public string? Image { get; set; }
        public bool IsMain { get; set; }
        public bool Visible { get; set; }

        public Guid EngineUnitId { get; set; }
        public virtual EngineUnit? EngineUnit { get; set; }
    }
}
