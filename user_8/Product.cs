using System;
using System.Collections.Generic;
using System.IO;

namespace user_8;

public partial class Product
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal Price { get; set; }

    public int SupplyId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int Discount { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; } = null!;

    public string? image;

    public string? Image { 
        get
        {
            if (image == null)
            {
                return null;
            }
            else
            {
                return Path.Combine(Directory.GetCurrentDirectory(), "image", image);
            }
        }
        set => image = value;
    }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier Supply { get; set; } = null!;

    public bool isHighDiscount => Discount > 17;

    public bool IsOutStock => Quantity == 0;

    public bool HasDiscount => Discount > 0;

    public decimal FinalPrice
    {
        get
        {
            decimal discountValue = Price * Discount / 100m;
            return Price - discountValue;
        }
    }
}
