using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceResponse>>> GetServices([FromQuery] bool activeOnly = false)
        {
             var query = _context.Services.AsQueryable();

            if (activeOnly)
            {
                query = query.Where(s => s.Active);
            }

            var services = await query.ToListAsync();

            return Ok(services.Select(s => new ServiceResponse
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                BasePrice = s.BasePrice,
                EstimatedTimeMinutes = s.EstimatedTimeMinutes,
                Active = s.Active
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceResponse>> GetService(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            return new ServiceResponse
            {
                Id = service.Id,
                Name = service.Name,
                Code = service.Code,
                BasePrice = service.BasePrice,
                EstimatedTimeMinutes = service.EstimatedTimeMinutes,
                Active = service.Active
            };
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponse>> CreateService(CreateServiceRequest request)
        {
            var service = new Service
            {
                Name = request.Name,
                Code = request.Code, // Optional, but if null we will generate it
                BasePrice = request.BasePrice,
                EstimatedTimeMinutes = request.EstimatedTimeMinutes,
                Active = request.Active
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            // Auto-generate Code if not provided
            if (string.IsNullOrEmpty(service.Code))
            {
                service.Code = $"SRV-{service.Id:D4}"; // e.g. SRV-0001
                await _context.SaveChangesAsync();
            }

            return CreatedAtAction(nameof(GetService), new { id = service.Id }, new ServiceResponse
            {
                Id = service.Id,
                Name = service.Name,
                Code = service.Code,
                BasePrice = service.BasePrice,
                EstimatedTimeMinutes = service.EstimatedTimeMinutes,
                Active = service.Active
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, UpdateServiceRequest request)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            service.Name = request.Name;
            service.Code = request.Code;
            service.BasePrice = request.BasePrice;
            service.EstimatedTimeMinutes = request.EstimatedTimeMinutes;
            service.Active = request.Active;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Services.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            // Soft delete might be better, but for now hard delete
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
