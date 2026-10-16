using System;
using System.Collections.Generic;

namespace POSSystem.Domain.Entities;

public partial class Tbluser
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string UserLevel { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime DateCreated { get; set; }

    public string? CreatedBy { get; set; }
}
