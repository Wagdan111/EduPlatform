using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.InstructorSites
{
    public class UpdateInstructorSiteDto
    {
        [Required]
        [StringLength(50)]
        public string SiteName { get; set; } = null!;

        [Required]
        [StringLength(2048)]
        public string LogoUrl { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string CustomDomain { get; set; } = null!;
    }
}
