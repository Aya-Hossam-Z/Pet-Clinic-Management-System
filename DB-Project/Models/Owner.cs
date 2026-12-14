using System;
using System.Collections.Generic;

namespace DB_Project.Models;

public partial class Owner
{
    public string OwnerId { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
