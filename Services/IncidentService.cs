
using incident_api.Dtos;
using incident_api.Interface;
using incident_api.Models;
using incident_api.Data;
using Microsoft.EntityFrameworkCore;

namespace incident_api.Services
{
    public class IncidentService(IncidentResponseDbContext db) : IIncidentService
    {   
        private readonly IncidentResponseDbContext  _db = db;      
        public async Task<IncidentRequestResponse> CreateIncidentAsync(CreateIncidentRequest req)
        {   
            int code = await _db.Incidents.Where(i => i.ReferenceCode.StartsWith("INC")).MaxAsync(i => i.Id);
            var id = await _db.Incidents.Select(i => i.ReferenceCode).CountAsync();
            var incident = new Incident()
            {
                Title = req.Title,
                
                Description = req.Description,
                ReferenceCode = $"INC-{code:D4}",
                ReportedBy = req.ReportedBy,
                Priority = req.Priority,
                Status = req.Status,
                CreatedAt = DateTime.UtcNow
            };

            _db.Incidents.Add(incident);
            await _db.SaveChangesAsync();

            return await Task.FromResult(ToDto(incident));

        }

        public async Task<bool> DeleteIncidentAsync(int id)
        {
            var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id ==id);
            if(incident is null)
            {
                return false;
            } 

            _db.Incidents?.Remove(incident);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IncidentRequestResponse> GetByIdAsync(int id)
        {
            var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id == id) ?? 
                throw new KeyNotFoundException();
            
            return ToDto(incident);
        }

        public async Task<List<IncidentRequestResponse>> GetIncidentsAsync()
        {
            var result = await _db.Incidents.ToListAsync();
            return result.Select(ToDto).ToList();
        }

        public async Task<IncidentRequestResponse> UpdateIncidentAsync(int id,UpdateIncidentRequest req)
        {
            var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id ==id);
            if(incident is null)
            {
                throw new KeyNotFoundException();
            } 

            incident.Title = req.Title;
            incident.Description = req.Description;
            incident.Status = req.Status;
            incident.Priority = req.Priority;
            incident.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return ToDto(incident);

        }

        private static IncidentRequestResponse ToDto(Incident incident)
        {
            return new IncidentRequestResponse
            {
                Id = incident.Id,
                ReferenceCode = incident.ReferenceCode,
                Title = incident.Title,
                Description = incident.Description,
                ReportedBy = incident.ReportedBy,
                Priority = incident.Priority,
                Status = incident.Status,
                CreatedAt = incident.CreatedAt
            };
        }

        public async Task<bool> UpdateStatus(int id, IncidentStatusUpdate req)
        {
            var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id ==id);
            if(incident is null)
            {
                return false;
            }

            incident.Status = req.Status;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignTechnician(int id)
        {
            var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id ==id);
            if(incident is null)
            {
                throw new KeyNotFoundException();
            }
            if(incident.TechnicianId is not null)
            {
                throw new InvalidOperationException();
            }
            
            var activeTechs = await _db.Technicians.Where(t => t.IsActive).ToListAsync();
            if(activeTechs.Count < 0)
            {
                throw new InvalidOperationException();
            }
            Technician tech = activeTechs[Random.Shared.Next(activeTechs.Count)];
            incident.TechnicianId = tech.Id;

            await _db.SaveChangesAsync();
            return true;
        
        }
    }

   
}