using EduPlatform.Application.DTOs.LessonContents;
//using EduPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Lessons
{
    public class LessonResponseDto
    {
        public int LessonId { get; set; }

        public int SectionId { get; set; }

        public string Title { get; set; } = null!;

        public int SortOrder { get; set; }

        public int CourseId { get; set; }

        public IEnumerable<LessonContentResponseDto> LessonContents { get; set; }
                = new List<LessonContentResponseDto>();
    }
}
