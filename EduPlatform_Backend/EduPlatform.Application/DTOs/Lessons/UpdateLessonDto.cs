using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Lessons
{
    public class UpdateLessonDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = null!;
    }
}
