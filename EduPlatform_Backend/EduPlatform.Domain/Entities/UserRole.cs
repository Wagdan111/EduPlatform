using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class UserRole
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public DateTime AssignedAt { get; set; }
}
