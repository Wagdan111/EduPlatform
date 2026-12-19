using EduPlatform.Application.DTOs.Courses;
//using EduPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Instructors
{
    public class InstructorResponseDto
    {
        public int InstructorId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        IEnumerable<CourseResponseDto> Courses { get; set; } = new List<CourseResponseDto>();
    }
}
