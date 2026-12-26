using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace incident_api.Dtos
{
    public record CreateTechnicianRequest
    {   
        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Messge is required" )]
        public string FullName { get; set; } = null!;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}