using System;
using System.Collections.Generic;

namespace EcoMedicApi.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }

    public string DisplayName { get; set; } = null!;

    public string Specialty { get; set; } = null!;

    public string Experience { get; set; } = null!;

    public string Location { get; set; } = null!;

    public virtual ICollection<SavedDoctor> SavedDoctors { get; set; } = new List<SavedDoctor>();

    public virtual User User { get; set; } = null!;
}
