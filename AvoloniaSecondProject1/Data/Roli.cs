using System;
using System.Collections.Generic;

namespace AvoloniaSecondProject1.Data;

public partial class Roli
{
    public int IdRoli { get; set; }

    public string? Nazvanie { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
