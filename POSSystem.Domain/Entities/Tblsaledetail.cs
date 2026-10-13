using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblsaledetail
{
    public int Id { get; set; }

    public string? TransNo { get; set; }

    public int? ProductCode { get; set; }

    public string? Description { get; set; }

    public string? UnitOfMeasure { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? DiscAmount { get; set; }

    public decimal? AveCost { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual Tblsale? TransNoNavigation { get; set; }
}
