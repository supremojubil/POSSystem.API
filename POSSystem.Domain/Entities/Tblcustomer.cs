using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblcustomer
{
    public int CustomerCode { get; set; }

    public string CustomerName { get; set; } = null!;

    public string? CustomerAddress { get; set; }

    public string? ContactNo { get; set; }

    public string? EmailAddress { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DateCreated { get; set; }

    public DateTime? DateUpdated { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? DateCancelled { get; set; }

    public string? CancelledBy { get; set; }

    public string? CancelRemarks { get; set; }
}
