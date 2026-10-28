using Z_Store.Core.Common.Enums;

namespace Z_Store.Core.Common.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public Guid UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }

        public CurrentState CurrentState { get; set; }
    }
}
