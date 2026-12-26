using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace incident_api.Dtos
{
    public class CreateIncidentRequest
    {   
        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Title is required" )]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Description is required" )]
        public string Description { get; set; } = null!;
        
        [Required,StringLength(50 , MinimumLength = 5 , ErrorMessage = "Reporter name required")]
        public string ReportedBy { get; set; } = null!;
        public IncidentPriority Priority { get; set; }
        public IncidentStatus Status { get; set; }
        
    }
}