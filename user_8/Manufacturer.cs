using System;
using System.Collections.Generic;

namespace user_8;

public partial class Manufacturer
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
