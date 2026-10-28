using Z_Store.Core.Common.Enums;

namespace Z_Store_Application.Common.DTOs.BaseDTO
{
    public class BaseDTO
    {
        public Guid Id { get; set; }
        public CurrentState CurrentState { get; set; }
    }
}
