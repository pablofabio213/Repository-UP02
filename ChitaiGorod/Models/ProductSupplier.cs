using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class ProductSupplier
{
    public int IdSupplier { get; set; }

    public int ProductId { get; set; }

    public int Id { get; set; }

    public virtual Supplier IdSupplierNavigation { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
