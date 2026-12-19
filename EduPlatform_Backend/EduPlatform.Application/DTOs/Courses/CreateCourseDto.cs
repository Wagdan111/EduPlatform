using EduPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Courses
{
    public class CreateCourseDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(30)]
        public string Code { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public decimal? DurationHours { get; set; }
    }
}
