using System;
using System.Collections.Generic;

namespace ChitaiGorod.Models;

public partial class Street
{
    public string Name { get; set; } = null!;

    public int CityId { get; set; }

    public int Id { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual City City { get; set; } = null!;
}
