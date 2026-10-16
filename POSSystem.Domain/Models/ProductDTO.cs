using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ProductDTO {
        public int ProductCode { get; set; }
        public string Description { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? ProductCategory { get; set; }
        public decimal? RetailPrice { get; set; }
        public decimal? AveCost { get; set; }
        public string? Status { get; set; }
        public DateTime? DateCreated { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DateCancelled { get; set; }
        public string? CancelledBy { get; set; }
        public string? CancelRemarks { get; set; }
    }
}
