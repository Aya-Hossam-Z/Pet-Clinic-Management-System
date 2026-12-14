using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class Doctor
{
    public string DoctorId { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Specialization { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
