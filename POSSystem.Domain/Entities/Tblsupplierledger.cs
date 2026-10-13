using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblsupplierledger
{
    public int Id { get; set; }

    public DateTime? Datereference { get; set; }

    public string? TransNo { get; set; }

    public string? TransType { get; set; }

    public int? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Balance { get; set; }
}
