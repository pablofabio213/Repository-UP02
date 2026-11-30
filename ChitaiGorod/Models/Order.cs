using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly? DataOrder { get; set; }

    public DateOnly? DataDelivery { get; set; }

    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string CodeTovar { get; set; } = null!;

    public int StatusId { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
