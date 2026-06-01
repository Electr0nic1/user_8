using System;
using System.Collections.Generic;

namespace user_8;

public partial class OrderProduct
{
    public string Article { get; set; } = null!;

    public int Quantity { get; set; }

    public int OrderId { get; set; }

    public virtual Product ArticleNavigation { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
