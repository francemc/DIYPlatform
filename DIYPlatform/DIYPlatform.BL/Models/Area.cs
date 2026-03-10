using System;
using System.Collections.Generic;

namespace DIYPlatform.BL.Models;

public partial class Area
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Model> Models { get; } = new List<Model>();
}
