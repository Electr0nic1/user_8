using System;
using System.Collections.Generic;

namespace user_8;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly DateOrder { get; set; }

    public DateOnly DateDelivery { get; set; }

    public int DeliveryId { get; set; }

    public int UserId { get; set; }

    public int Code { get; set; }

    public int StatusId { get; set; }

    public virtual Delivery Delivery { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public string Articles
    {
        get
        {
            return string.Join(
                ", ",
                OrderProducts.Select(op => op.Article)
            );
        }
    }
}
