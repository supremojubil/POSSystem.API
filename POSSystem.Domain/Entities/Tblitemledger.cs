using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblitemledger
{
    public int Id { get; set; }

    public string? TransNo { get; set; }

    public DateTime? DateReference { get; set; }

    public string? TransType { get; set; }

    public string? WarehouseCode { get; set; }

    public decimal? QtyIn { get; set; }

    public decimal? QtyOut { get; set; }

    public decimal? BalanceQty { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? AveCost { get; set; }
}
