using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsEmailVerified { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<InstructorSiteMember> InstructorSiteMembers { get; set; } = new List<InstructorSiteMember>();

    public virtual ICollection<InstructorSite> InstructorSites { get; set; } = new List<InstructorSite>();

    public virtual ICollection<PlatformPurchase> PlatformPurchases { get; set; } = new List<PlatformPurchase>();

    public virtual ICollection<UserLoginCode> UserLoginCodes { get; set; } = new List<UserLoginCode>();
}
