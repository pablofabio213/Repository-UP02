using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class Supplier
{
    public string Name { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<ProductSupplier> ProductSuppliers { get; set; } = new List<ProductSupplier>();
}
