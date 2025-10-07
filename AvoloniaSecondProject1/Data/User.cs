using System;
using System.Collections.Generic;

namespace AvoloniaSecondProject1.Data;

public partial class User
{
    public int IdUser { get; set; }

    public string? FullName { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Description { get; set; }

    public int? IdRoli { get; set; }

    public virtual ICollection<Baskets> Baskets { get; set; } = new List<Baskets>();

    public virtual Roli? IdRoliNavigation { get; set; }

    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();

    public virtual ICollection<Baskets> Basket { get; set; } = new List<Baskets>();
}
}
