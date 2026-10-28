using Z_Store.Core.Common.Entities;

namespace Z_Store.Core.Entities.E_Engine
{
    public class EngineImage : BaseEntity
    {
        public string? Image { get; set; }
        public bool isMain { get; set; }
        public bool Visible { get; set; }

        public Guid MotorId { get; set; }
        public virtual Engine? Motor { get; set; }
    }
}
