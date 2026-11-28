using System;
using System.Collections.Generic;

namespace EcoMedicApi.Models;

public partial class SavedDoctor
{
    public int SavedId { get; set; }

    public int UserId { get; set; }

    public int DoctorId { get; set; }

    public DateTime? SavedAt { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
