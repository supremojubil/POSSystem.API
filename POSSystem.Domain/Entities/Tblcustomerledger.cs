using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblcustomerledger
{
    public int Id { get; set; }

    public DateTime? DateReference { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? TransType { get; set; }

    public string? TransNo { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Balance { get; set; }

    public string? Remarks { get; set; }
}
