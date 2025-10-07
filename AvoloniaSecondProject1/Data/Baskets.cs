using System;
using System.Collections.Generic;

namespace AvoloniaSecondProject1.Data;

public partial class Baskets
{
    public int BasketId { get; set; }

    public int? Count { get; set; }

    public int? IdUser { get; set; }

    public int? ItemsId { get; set; }

    public virtual User? IdUserNavigation { get; set; }

    public virtual Item? Items { get; set; }
}
