using EduPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.PlatformPurchases
{
    public class PlatformPurchaseResponseDto
    {
        public int PlatformPurchaseId { get; set; }

        public int InstructorId { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal Amount { get; set; }

        public enPlatformPurchaseStatus Status { get; set; }
    }
}
