using EduPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.InstructorSites
{
    public class InstructorSiteResponseDto
    {
        public int InstructorSiteId { get; set; }

        public int InstructorId { get; set; }

        public string SiteName { get; set; } = null!;

        public string LogoUrl { get; set; } = null!;

        public string CustomDomain { get; set; } = null!;

        public DateTime TrialStartDate { get; set; }

        public DateTime TrialEndDate { get; set; }

        public enSiteStatus SiteStatus { get; set; }
    }
}
