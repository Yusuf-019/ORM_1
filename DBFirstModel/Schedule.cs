using System;
using System.Collections.Generic;

namespace ORM_1.DBFirstModel;

public partial class Schedule
{
    public int Id { get; set; }

    public int? FromCityId { get; set; }

    public int? ToCityId { get; set; }

    public int? AirplaneId { get; set; }

    public int? PilotId { get; set; }

    public DateTime DepartureTime { get; set; }

    public DateTime ArrivalTime { get; set; }

    public virtual Airplane? Airplane { get; set; }

    public virtual City? FromCity { get; set; }

    public virtual Pilot? Pilot { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual City? ToCity { get; set; }
}
