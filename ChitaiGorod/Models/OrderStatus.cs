using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class OrderStatus
{
    public string Name { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
