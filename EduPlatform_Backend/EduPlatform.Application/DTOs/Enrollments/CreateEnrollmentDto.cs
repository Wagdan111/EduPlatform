using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Enrollments
{
    public class CreateEnrollmentDto
    {
        [Range(1,int.MaxValue)]
        public int CourseId { get; set; }
    }
}
