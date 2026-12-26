using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace incident_api.Dtos
{
    public record IncidentStatusUpdate
    {
        public IncidentStatus Status { get; set; }
    }
}