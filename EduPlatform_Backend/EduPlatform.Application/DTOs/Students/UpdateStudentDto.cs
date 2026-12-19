using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Students
{
    public class UpdateStudentDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(260)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [StringLength(30)]
        public string? Phone { get; set; }
    }
}
