using System;
using System.Collections.Generic;

namespace user_8;

public partial class Delivery
{
    public int Id { get; set; }

    public int Index { get; set; }

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public int House { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public string FullAddress => $"{Index}, г. {City}, ул. {Street} д. {House}";
}
