using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class UserLoginCode
{
    public int LoginCodeId { get; set; }

    public int UserId { get; set; }

    public string CodeHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int Purpose { get; set; }

    public int Attempts { get; set; }

    public DateTime? RevokedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
