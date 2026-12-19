using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.LessonContents
{
    public class CreateLessonContentDto
    {
        [Range(1,int.MaxValue)] 
        public int LessonId { get; set; }

        [Required]
        [StringLength(20)]
        public string ContentType { get; set; } = null!;

        public string? Content { get; set; }

        [StringLength(2048)]
        public string? FileUrl { get; set; }
    }
}
