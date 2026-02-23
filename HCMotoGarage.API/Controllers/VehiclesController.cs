using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleResponse>>> GetVehicles([FromQuery] int? clientId)
        {
            var query = _context.Vehicles.Include(v => v.Client).AsQueryable();

            if (clientId.HasValue)
            {
                query = query.Where(v => v.ClientId == clientId.Value);
            }

            var vehicles = await query.ToListAsync();

            return Ok(vehicles.Select(v => new VehicleResponse
            {
                Id = v.Id,
                ClientId = v.ClientId,
                ClientName = v.Client?.FullName,
                Brand = v.Brand,
                Model = v.Model,
                Year = v.Year,
                Plate = v.Plate,
                Color = v.Color,
                CurrentKm = v.CurrentKm,
                Notes = v.Notes,
                CreatedAt = v.CreatedAt
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleResponse>> GetVehicle(int id)
        {
            var vehicle = await _context.Vehicles.Include(v => v.Client).FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return new VehicleResponse
            {
                Id = vehicle.Id,
                ClientId = vehicle.ClientId,
                ClientName = vehicle.Client?.FullName,
                Brand = vehicle.Brand,
                Model = vehicle.Model,
                Year = vehicle.Year,
                Plate = vehicle.Plate,
                Color = vehicle.Color,
                CurrentKm = vehicle.CurrentKm,
                Notes = vehicle.Notes,
                CreatedAt = vehicle.CreatedAt
            };
        }

        [HttpPost]
        public async Task<ActionResult<VehicleResponse>> CreateVehicle(CreateVehicleRequest request)
        {
            // Validate if client exists
            if (!await _context.Clients.AnyAsync(c => c.Id == request.ClientId))
            {
                return BadRequest("Client not found");
            }

            var vehicle = new Vehicle
            {
                ClientId = request.ClientId,
                Brand = request.Brand,
                Model = request.Model,
                Year = request.Year,
                ModelYear = request.ModelYear,
                Plate = request.Plate,
                Color = request.Color,
                CurrentKm = request.CurrentKm,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            // Load client for response
            await _context.Entry(vehicle).Reference(v => v.Client).LoadAsync();

            return CreatedAtAction(nameof(GetVehicle), new { id = vehicle.Id }, new VehicleResponse
            {
                Id = vehicle.Id,
                ClientId = vehicle.ClientId,
                ClientName = vehicle.Client?.FullName,
                Brand = vehicle.Brand,
                Model = vehicle.Model,
                Year = vehicle.Year,
                Plate = vehicle.Plate,
                Color = vehicle.Color,
                CurrentKm = vehicle.CurrentKm,
                Notes = vehicle.Notes,
                CreatedAt = vehicle.CreatedAt
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, UpdateVehicleRequest request)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
            {
                return NotFound();
            }

            vehicle.Brand = request.Brand;
            vehicle.Model = request.Model;
            vehicle.Year = request.Year;
            vehicle.Plate = request.Plate;
            vehicle.Color = request.Color;
            vehicle.CurrentKm = request.CurrentKm;
            vehicle.Notes = request.Notes;

            if (vehicle.ClientId != request.ClientId)
            {
                 if (!await _context.Clients.AnyAsync(c => c.Id == request.ClientId))
                {
                    return BadRequest("Client not found");
                }
                vehicle.ClientId = request.ClientId;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Vehicles.Any(e => e.Id == id))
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
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
