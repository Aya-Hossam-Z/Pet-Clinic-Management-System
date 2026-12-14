using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class Pet
{
    public string PetId { get; set; } = null!;

    public string PetName { get; set; } = null!;

    public string? AnimalType { get; set; }

    public string? AnimalCategory { get; set; }

    public string? BreedId { get; set; }

    public int? AnimalAge { get; set; }

    public string OwnerId { get; set; } = null!;

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Owner Owner { get; set; } = null!;
}
