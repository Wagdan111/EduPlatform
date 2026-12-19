using EduPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Enrollments
{
    public   class UpdateEnrollmentDto
    {
        [Required]
        public enEnrollmentStatus Status { get; set; }
    }
}
