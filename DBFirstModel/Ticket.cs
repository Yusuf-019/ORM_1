using System;
using System.Collections.Generic;

namespace ORM_1.DBFirstModel;

public partial class Ticket
{
    public int Id { get; set; }

    public int? ScheduleId { get; set; }

    public int? FlightTypeId { get; set; }

    public string PassengerName { get; set; } = null!;

    public int Price { get; set; }

    public virtual FlightType? FlightType { get; set; }

    public virtual Schedule? Schedule { get; set; }
}
