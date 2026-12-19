using System;
using System.Collections.Generic;

namespace EduPlatform.Infrastructure;

public partial class Student
{
    public int StudentId { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
}
