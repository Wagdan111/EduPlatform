using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.LessonProgress
{
    public class UpdateLessonProgressDto
    {
        [Required]
        public bool IsCompleted { get; set; }
    }
}
