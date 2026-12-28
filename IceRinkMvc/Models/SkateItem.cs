using System;
using System.Collections.Generic;

namespace IceRinkMvc.Models;

public partial class SkateItem
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Size { get; set; } = null!;

    public decimal HourlyRate { get; set; }

    public int TotalQty { get; set; }

    public int AvailableQty { get; set; }

    public virtual ICollection<RentalItem> RentalItems { get; set; } = new List<RentalItem>();
}
