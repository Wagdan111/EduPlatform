using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? DurationHours { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public string Status { get; set; } = null!;

    public int InstructorSiteId { get; set; }

    public int InstructorSiteMemberId { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual InstructorSite InstructorSite { get; set; } = null!;

    public virtual InstructorSiteMember InstructorSiteMember { get; set; } = null!;

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}
