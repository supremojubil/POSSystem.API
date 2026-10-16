using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblwarehouseitemdetail
{
    public int Id { get; set; }

    public string? WarehouseCode { get; set; }

    public int? ProductCode { get; set; }

    public int? Qty { get; set; }

    public decimal? AveCost { get; set; }

    public decimal? RetailPrice { get; set; }

    public string? UnitOfMeasure { get; set; }

    public string? Description { get; set; }
}
