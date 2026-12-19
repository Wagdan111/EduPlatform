using EduPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Courses
{
    public class CourseResponseDto
    {
        public int CourseId { get; set; }

        public string Title { get; set; } = null!;

        public string Code { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? DurationHours { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? PublishedAt { get; set; }

        public enCourseStatus Status { get; set; }

        public int InstructorId { get; set; }

        public string InstructorName { get; set; } = null!;
    }
}
