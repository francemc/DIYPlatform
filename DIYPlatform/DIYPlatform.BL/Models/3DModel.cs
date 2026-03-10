using System;
using System.Collections.Generic;

namespace DIYPlatform.BL.Models;

public partial class 3DModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public int AreaId { get; set; }

    public int? CreatedByUserId { get; set; }

    public bool IsApproved { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual ICollection<FriendRequest> Comments { get; } = new List<FriendRequest>();

    public virtual User? CreatedByUser { get; set; } = null; 

    public virtual ICollection<ModelTag> ModelTags { get; set;  } = new List<ModelTag>();
}
