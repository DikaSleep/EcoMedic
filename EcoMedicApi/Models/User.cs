using System;
using System.Collections.Generic;

namespace EcoMedicApi.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    public virtual ICollection<SavedDoctor> SavedDoctors { get; set; } = new List<SavedDoctor>();

    public virtual ICollection<WasteRecord> WasteRecords { get; set; } = new List<WasteRecord>();
}
