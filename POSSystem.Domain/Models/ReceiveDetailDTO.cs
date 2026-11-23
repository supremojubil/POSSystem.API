using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ReceiveDetailDTO {
        public int Id { get; set; }

        public string? TransNo { get; set; }

        public int? ProductCode { get; set; }

        public string? Description { get; set; }

        public string? UnitOfMeasure { get; set; }

        public decimal? Qty { get; set; }

        public decimal? UnitCost { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? DiscAmount { get; set; }

    }
}
