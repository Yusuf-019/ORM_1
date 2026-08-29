using System;
using System.Collections.Generic;

namespace ORM_1.DBFirstModel;

public partial class Airplane
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Model { get; set; } = null!;

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
