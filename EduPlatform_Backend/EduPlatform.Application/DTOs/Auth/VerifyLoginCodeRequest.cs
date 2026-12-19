using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Auth
{
    public class VerifyLoginCodeRequest
    {
        [Required]
        [StringLength(500)]
        [RegularExpression(@"^\d{6}$")]
        public string Code { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = null!;
    }
}
