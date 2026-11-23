using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblreceive
{
    public string TransNo { get; set; } = null!;

    public DateTime? DateReference { get; set; }

    public int? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string? WarehouseCode { get; set; }

    public string? TransType { get; set; }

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

    public virtual ICollection<Tblreceiveitemdetail> Tblreceiveitemdetail { get; set; } = new List<Tblreceiveitemdetail>();
}
