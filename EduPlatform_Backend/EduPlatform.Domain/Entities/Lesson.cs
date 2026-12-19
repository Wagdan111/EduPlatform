using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class Lesson
{
    public int LessonId { get; set; }

    public int SectionId { get; set; }

    public string Title { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual ICollection<LessonContent> LessonContents { get; set; } = new List<LessonContent>();

    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    public virtual Section Section { get; set; } = null!;
}
