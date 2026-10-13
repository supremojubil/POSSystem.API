using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblsystemsetting
{
    public int Id { get; set; }

    public string? CompanyName { get; set; }

    public string? CompanyAddress { get; set; }

    public string? ContactNo { get; set; }

    public string? Email { get; set; }

    public string? Tin { get; set; }

    public string? ReceiptFooter { get; set; }

    public string? Vattype { get; set; }

    public decimal? Vatrate { get; set; }
}
