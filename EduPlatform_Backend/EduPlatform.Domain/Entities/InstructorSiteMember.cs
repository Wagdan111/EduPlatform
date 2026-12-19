using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class InstructorSiteMember
{
    public int InstructorSiteMemberId { get; set; }

    public int InstructorSiteId { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual InstructorSite InstructorSite { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
