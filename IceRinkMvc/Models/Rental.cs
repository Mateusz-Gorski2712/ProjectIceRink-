using System;
using System.Collections.Generic;

namespace IceRinkMvc.Models;

public partial class Rental
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int SessionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<RentalItem> RentalItems { get; set; } = new List<RentalItem>();

    public virtual ICollection<RentalStatusLog> RentalStatusLogs { get; set; } = new List<RentalStatusLog>();

    public virtual Session Session { get; set; } = null!;
}
