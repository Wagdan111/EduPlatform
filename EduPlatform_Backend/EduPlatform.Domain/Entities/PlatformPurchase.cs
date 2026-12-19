using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class PlatformPurchase
{
    public int PlatformPurchaseId { get; set; }

    public int UserId { get; set; }

    public int InstructorSiteId { get; set; }

    public DateTime PurchaseDate { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public virtual InstructorSite InstructorSite { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
