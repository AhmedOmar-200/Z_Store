using Z_Store.Core.Enums.E_Engine;

namespace Z_Store.Core.Entities.E_Engine
{
    public class EngineUnit
    { 
        public Guid EngineId { get; set; }
        public virtual Engine? Engine { get; set; }

        public string SerialNumber { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }
        public string? PurchaseInvoice { get; set; }

        public decimal SellingPrice { get; set; }
        public string? SellingInvoice { get; set; }

        public decimal? Offer { get; set; }

        public EngineState EngineState { get; set; }
        public InventoryStatus InventoryStatus { get; set; }
    }
}
