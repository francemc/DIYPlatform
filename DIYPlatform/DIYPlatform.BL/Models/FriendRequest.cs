using System;
using System.Collections.Generic;

namespace DIYPlatform.BL.Models;

public partial class FriendRequest
{
    public int Id { get; set; }

    public string Content { get; set; } = null!;

    public int ModelId { get; set; }

    public int? UserId { get; set; }

    public DateTime PostedAt { get; set; }

    public virtual Model Model { get; set; } = null!;

    public virtual User? User { get; set; }
}
