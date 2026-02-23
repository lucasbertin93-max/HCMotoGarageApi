using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientResponse>>> GetClients()
        {
            var clients = await _context.Clients.ToListAsync();
            return Ok(clients.Select(c => new ClientResponse
            {
                Id = c.Id,
                FullName = c.FullName,
                Document = c.Document,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                CreatedAt = c.CreatedAt
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientResponse>> GetClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return new ClientResponse
            {
                Id = client.Id,
                FullName = client.FullName,
                Document = client.Document,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
                CreatedAt = client.CreatedAt
            };
        }

        [HttpPost]
        public async Task<ActionResult<ClientResponse>> CreateClient(CreateClientRequest request)
        {
            var client = new Client
            {
                FullName = request.FullName,
                Document = request.Document,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                CreatedAt = DateTime.UtcNow
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, new ClientResponse
            {
                Id = client.Id,
                FullName = client.FullName,
                Document = client.Document,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
                CreatedAt = client.CreatedAt
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, UpdateClientRequest request)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            client.FullName = request.FullName;
            client.Document = request.Document;
            client.Phone = request.Phone;
            client.Email = request.Email;
            client.Address = request.Address;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clients.Any(e => e.Id == id))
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
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
