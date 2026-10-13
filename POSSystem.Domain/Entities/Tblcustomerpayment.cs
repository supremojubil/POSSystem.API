using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblcustomerpayment
{
    public string TransNo { get; set; } = null!;

    public DateTime? DateReference { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public DateTime? InvDate { get; set; }

    public string? InvNo { get; set; }

    public decimal? PayAmount { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public DateTime? DateUpdated { get; set; }

    public string? UpdatedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? DateCancelled { get; set; }

    public string? CancelledBy { get; set; }

    public string? CancelRemarks { get; set; }

    public virtual ICollection<Tblcustomerpaymentdetail> Tblcustomerpaymentdetail { get; set; } = new List<Tblcustomerpaymentdetail>();
}
