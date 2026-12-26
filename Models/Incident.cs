
using System.ComponentModel.DataAnnotations;

namespace incident_api.Models
{
    public class Incident
    {   
        [Key]
        public int Id { get; set; }

        public string ReferenceCode { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Title { get; set; } = null!;
        
        [Required, StringLength(200)]
        public string Description { get; set; } = null!;
        
        [Required, MaxLength(50)]
        public string ReportedBy { get; set; } = null!;
        public IncidentPriority Priority { get; set; }
        public IncidentStatus Status { get; set; }
        
        public int? TechnicianId { get; set; }
        public Technician? Technician { get; set; } 
        public IncidentComment? Comment {get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }


    }
}