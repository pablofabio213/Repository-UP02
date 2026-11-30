using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class User
{
    public int RolesId { get; set; }

    public string Lastname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Surname { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role Roles { get; set; } = null!;
}
