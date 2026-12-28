using System;
using System.Collections.Generic;

namespace IceRinkMvc.Models;

public partial class Session
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int Capacity { get; set; }

    public int SoldTickets { get; set; }

    public decimal TicketPrice { get; set; }

    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
