using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblproductlist
{
    public int ProductCode { get; set; }

    public string Description { get; set; } = null!;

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
