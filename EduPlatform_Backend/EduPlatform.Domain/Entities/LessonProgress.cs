using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class LessonProgress
{
    public int StudentId { get; set; }

    public int LessonId { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Lesson Lesson { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
