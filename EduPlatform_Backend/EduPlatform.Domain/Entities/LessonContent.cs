using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class LessonContent
{
    public int LessonContentId { get; set; }

    public int LessonId { get; set; }

    public string ContentType { get; set; } = null!;

    public string? Content { get; set; }

    public string? FileUrl { get; set; }

    public int SortOrder { get; set; }

    public virtual Lesson Lesson { get; set; } = null!;
}
