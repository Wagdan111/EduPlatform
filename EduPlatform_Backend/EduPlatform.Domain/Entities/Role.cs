using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class Role
{
    public int RoleId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public string RoleScope { get; set; } = null!;

    public virtual ICollection<InstructorSiteMember> InstructorSiteMembers { get; set; } = new List<InstructorSiteMember>();
}
