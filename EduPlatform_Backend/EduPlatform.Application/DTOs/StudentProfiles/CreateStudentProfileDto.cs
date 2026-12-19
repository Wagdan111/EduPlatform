using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.StudentProfiles
{
    public class CreateStudentProfileDto
    {
        [StringLength(30)]
        public string? Phone { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }
    }
}
