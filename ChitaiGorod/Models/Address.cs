using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class Address
{
    public string? MailHouse { get; set; }

    public int StreetId { get; set; }

    public string? NumberHouse { get; set; }

    public int Id { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Street Street { get; set; } = null!;
}
