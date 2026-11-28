using System;
using System.Collections.Generic;

namespace EcoMedicApi.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<WasteRecord> WasteRecords { get; set; } = new List<WasteRecord>();
}
