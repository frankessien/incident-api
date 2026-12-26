
using System.ComponentModel.DataAnnotations;

namespace incident_api.Models
{
    public class IncidentComment
    {   
        [Key]
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public Incident Incident { get; set; } = null!;

        [Required, StringLength(200)]
        public string Message { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        [Required, MaxLength(100)]
        public string Author { get; set; } = null!;
    }

}