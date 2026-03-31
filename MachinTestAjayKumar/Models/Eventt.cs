using System;
using System.Collections.Generic;

namespace MachinTestAjayKumar.Models;

public partial class Eventt
{
    public int Id { get; set; }

    public string? EventName { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Organizer { get; set; }
    public string? Descriptions { get; set; }
}
