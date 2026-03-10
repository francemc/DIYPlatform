using System;
using System.Collections.Generic;

namespace DIYPlatform.BL.Models;

public partial class Tag
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<ModelTag> ModelTags { get; } = new List<ModelTag>();
}
