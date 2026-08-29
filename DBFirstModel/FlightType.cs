using System;
using System.Collections.Generic;

namespace ORM_1.DBFirstModel;

public partial class FlightType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
