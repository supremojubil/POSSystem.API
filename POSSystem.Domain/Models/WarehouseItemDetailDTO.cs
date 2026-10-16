using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class WarehouseItemDetailDTO {
        public int Id { get; set; }
        public string? WarehouseCode { get; set; }
        public int? ProductCode { get; set; }
        public int? Qty { get; set; }
        public decimal? AveCost { get; set; }
        public decimal? RetailPrice { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Description { get; set; }
    }
}
