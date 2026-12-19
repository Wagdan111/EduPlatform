using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.StudentProfiles
{
    public class StudentProfileResponseDto
    {
        public string? Phone { get; set; }

        public string? Country { get; set; }
    }
}
