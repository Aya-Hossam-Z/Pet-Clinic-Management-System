using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class Treatment
{
    public string TreatmentId { get; set; } = null!;

    public string? MedicineName { get; set; }

    public string? Dosage { get; set; }

    public string? Duration { get; set; }

    public string RecordId { get; set; } = null!;

    public virtual MedicalRecord Record { get; set; } = null!;
}
