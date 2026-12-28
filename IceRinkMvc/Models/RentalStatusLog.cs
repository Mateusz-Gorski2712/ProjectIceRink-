using System;
using System.Collections.Generic;

namespace IceRinkMvc.Models;

public partial class RentalStatusLog
{
    public int Id { get; set; }

    public int RentalId { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public DateTime ChangedAt { get; set; }

    public virtual Rental Rental { get; set; } = null!;
}
