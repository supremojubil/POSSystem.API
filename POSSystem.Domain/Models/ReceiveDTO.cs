using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ReceiveDTO {
        public string TransNo { get; set; }

        public DateTime? DateReference { get; set; }

        public int? SupplierCode { get; set; }

        public string? SupplierName { get; set; }

        public string? WarehouseCode { get; set; }

        public DateTime? InvDate { get; set; }

        public string? InvNo { get; set; }

        public decimal? DiscAmount { get; set; }

        public decimal? GrossTotal { get; set; }

        public decimal? NetTotal { get; set; }

        public string? Status { get; set; }

        public string? Remarks { get; set; }

        public string? Createdby { get; set; }

        public DateTime? DateUpdated { get; set; }

        public string? UpdatedBy { get; set; }

        public string? Cancelledby { get; set; }

        public DateTime? DateCancelled { get; set; }

        public string? CancelRemarks { get; set; }

        public List<ReceiveDetailDTO> ItemList = new List<ReceiveDetailDTO>();

    }
}
