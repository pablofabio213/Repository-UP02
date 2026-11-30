using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class Manufacturer
{
    public string Name { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
