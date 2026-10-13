using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblsupplierlist
{
    public int SupplierCode { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? Address { get; set; }

    public string? ContactPerson { get; set; }

    public string? ContactNo { get; set; }

    public string? EmailAddress { get; set; }

    public string? Tin { get; set; }

    public string? Status { get; set; }

    public DateTime? DateCreated { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? DateUpdated { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? DateCancelled { get; set; }

    public string? CancelledBy { get; set; }

    public string? CancelRemarks { get; set; }
}
