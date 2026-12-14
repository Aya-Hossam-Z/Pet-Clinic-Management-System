using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class MedicalRecord
{
    public string RecordId { get; set; } = null!;

    public string? Diagnosis { get; set; }

    public DateOnly? RecordDate { get; set; }

    public string AppointmentId { get; set; } = null!;

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
}
