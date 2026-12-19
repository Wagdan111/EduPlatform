using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.LessonContents
{
    public class LessonContentResponseDto
    {
        public int LessonId { get; set; }

        public int LessonContentId { get; set; }

        public string ContentType { get; set; } = null!;

        public string? Content { get; set; }

        public string? FileUrl { get; set; }

        public int SortOrder { get; set; }
    }
}
