using System;
using System.Collections.Generic;

namespace IceRinkMvc.Models;

public partial class RentalItem
{
    public int Id { get; set; }

    public int RentalId { get; set; }

    public int SkateItemId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual Rental Rental { get; set; } = null!;

    public virtual SkateItem SkateItem { get; set; } = null!;
}
