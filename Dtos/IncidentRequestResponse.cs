using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace incident_api.Dtos
{
    public class IncidentRequestResponse
    {
        public int Id { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ReportedBy { get; set; } = null!;
        public IncidentPriority Priority { get; set; }
        public IncidentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}