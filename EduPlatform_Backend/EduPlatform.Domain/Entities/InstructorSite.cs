using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class InstructorSite
{
    public int InstructorSiteId { get; set; }

    public int OwnerUserId { get; set; }

    public string SiteName { get; set; } = null!;

    public string LogoUrl { get; set; } = null!;

    public string CustomDomain { get; set; } = null!;

    public DateTime TrialStartDate { get; set; }

    public DateTime TrialEndDate { get; set; }

    public string SiteStatus { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<InstructorSiteMember> InstructorSiteMembers { get; set; } = new List<InstructorSiteMember>();

    public virtual User OwnerUser { get; set; } = null!;

    public virtual ICollection<PlatformPurchase> PlatformPurchases { get; set; } = new List<PlatformPurchase>();
}
