using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Favorite
{
    public int FavouriteId { get; set; }

    public int? UserId { get; set; }

    public int? PropertyId { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Property? Property { get; set; }

    public virtual User? User { get; set; }
}
