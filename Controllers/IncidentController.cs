using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using incident_api.Dtos;
using incident_api.Interface;
using Microsoft.AspNetCore.Mvc;

namespace incident_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentController(IIncidentService _service) : ControllerBase
    {   

        [HttpGet]
        public async Task<ActionResult<List<IncidentRequestResponse>>> GetAll()
        {
            var list = await _service.GetIncidentsAsync();
            return list.Count < 0 ? NoContent() : Ok(list);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<IncidentRequestResponse>> GetById(int id)
        {
            try
            {
                var query = _service.GetByIdAsync(id);
                return Ok(query);
                
            }
            catch (KeyNotFoundException )
            {
                return NotFound();
            }
        }
        

        [HttpPost]
        public async Task<ActionResult<IncidentRequestResponse>> Create(CreateIncidentRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var incident = await _service.CreateIncidentAsync(req);
            return CreatedAtAction(nameof(GetById),new {Id = incident.Id}, incident);
        }

        [HttpPatch("{Id}/status")]
        public async Task<ActionResult> UpdateStatus(int id, IncidentStatusUpdate  req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if(!await _service.UpdateStatus(id, req))
            {
                return NotFound();
            }
            return Ok(); // or can use NOContent 
        }

        [HttpPatch("{Id}/assign")]
        public async Task<ActionResult> AssignTechnician( int id)
        {
           try
           {
             var result = await _service.AssignTechnician(id);
             return Ok(result);

           }
           catch (KeyNotFoundException)
           {
                return BadRequest("Incident does not exist");
           }
            catch (InvalidOperationException)
            {
                return NoContent();
            }

        }
    }

   
}