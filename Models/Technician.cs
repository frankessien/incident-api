
using System.ComponentModel.DataAnnotations;

namespace incident_api.Models
{
    public class Technician
    {   
        [Key]
        public int Id { get; set; }

        [Required,MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required,EmailAddress]
        public string Email { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public ICollection<Incident> AssignedIncidents = [];

       
    }
}