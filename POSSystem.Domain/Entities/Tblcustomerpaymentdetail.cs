using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tblcustomerpaymentdetail
{
    public int Id { get; set; }

    public string? TransNo { get; set; }

    public string? InvTransNo { get; set; }

    public decimal? PayAmount { get; set; }

    public virtual Tblcustomerpayment? TransNoNavigation { get; set; }
}
