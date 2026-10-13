using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblsupplierpayment
{
    public string TransNo { get; set; } = null!;

    public DateTime? DateReference { get; set; }

    public int? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public DateTime? InvDate { get; set; }

    public string? InvNo { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? DateUpdated { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? DateCancelled { get; set; }

    public string? CancelledBy { get; set; }

    public string? CancelRemarks { get; set; }

    public string? Remarks { get; set; }

    public virtual ICollection<Tblsupplierpaymentdetail> Tblsupplierpaymentdetail { get; set; } = new List<Tblsupplierpaymentdetail>();
}
