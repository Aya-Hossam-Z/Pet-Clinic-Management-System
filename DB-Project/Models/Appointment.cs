using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class Appointment
{
    public string AppointmentId { get; set; } = null!;

    public DateOnly AppointmentDate { get; set; }

    public string? AppointmentTime { get; set; }

    public string? Status { get; set; }

    public string PetId { get; set; } = null!;

    public string DoctorId { get; set; } = null!;

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual MedicalRecord? MedicalRecord { get; set; }

    public virtual Pet Pet { get; set; } = null!;
}
