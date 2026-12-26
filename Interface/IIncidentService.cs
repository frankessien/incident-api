using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using incident_api.Dtos;

namespace incident_api.Interface
{
    public interface IIncidentService
    {
        Task<IncidentRequestResponse> CreateIncidentAsync(CreateIncidentRequest req);
        Task<IncidentRequestResponse> UpdateIncidentAsync(int id,UpdateIncidentRequest req);
        Task<bool> DeleteIncidentAsync(int id);
        Task<bool> UpdateStatus (int id,IncidentStatusUpdate req);
        Task<bool> AssignTechnician(int id);
        Task<List<IncidentRequestResponse>> GetIncidentsAsync();
        Task<IncidentRequestResponse> GetByIdAsync(int id);
    }
}