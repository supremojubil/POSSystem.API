using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ItemLedgerDTO {
        public int Id { get; set; }

        public string? TransNo { get; set; }

        public DateTime? DateReference { get; set; }

        public string? TransType { get; set; }

        public string? WarehouseCode { get; set; }

        public long? ProductCode { get; set; }

        public string Description { get; set; }

        public decimal? QtyIn { get; set; }

        public decimal? QtyOut { get; set; }

        public decimal? BalanceQty { get; set; }

        public decimal? UnitCost { get; set; }

        public decimal? AveCost { get; set; }
    }
}
