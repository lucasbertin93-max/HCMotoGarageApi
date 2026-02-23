using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponse>>> GetProducts([FromQuery] bool onlyLowStock = false)
        {
            var query = _context.Products.AsQueryable();

            if (onlyLowStock)
            {
                // Logic: Available (Physical - Reserved) <= MinStock
                query = query.Where(p => (p.QuantityOnHand - p.QuantityReserved) <= p.MinStockLevel);
            }

            var products = await query.ToListAsync();

            var response = products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Barcode = p.Barcode,
                Brand = p.Brand,
                Application = p.Application,
                Reference = p.Reference,
                CostPrice = p.CostPrice,
                SellPrice = p.SellPrice,
                MinStockLevel = p.MinStockLevel,
                TargetStockDays = p.TargetStockDays,
                QuantityOnHand = p.QuantityOnHand,
                QuantityReserved = p.QuantityReserved,
                QuantityAvailable = p.QuantityAvailable,
                CreatedAt = p.CreatedAt
            });

            return Ok(response);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Barcode = product.Barcode,
                Brand = product.Brand,
                Application = product.Application,
                Reference = product.Reference,
                CostPrice = product.CostPrice,
                SellPrice = product.SellPrice,
                MinStockLevel = product.MinStockLevel,
                TargetStockDays = product.TargetStockDays,
                QuantityOnHand = product.QuantityOnHand,
                QuantityReserved = product.QuantityReserved,
                QuantityAvailable = product.QuantityAvailable,
                CreatedAt = product.CreatedAt
            };
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductResponse>> CreateProduct(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Barcode = request.Barcode,
                Brand = request.Brand,
                Application = request.Application,
                Reference = request.Reference,
                CostPrice = request.CostPrice,
                SellPrice = request.SellPrice,
                MinStockLevel = request.MinStockLevel,
                TargetStockDays = request.TargetStockDays,
                QuantityOnHand = request.QuantityOnHand,
                QuantityReserved = 0, // Starts with 0 reserved
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Barcode = product.Barcode,
                Brand = product.Brand,
                Application = product.Application,
                Reference = product.Reference,
                CostPrice = product.CostPrice,
                SellPrice = product.SellPrice,
                MinStockLevel = product.MinStockLevel,
                TargetStockDays = product.TargetStockDays,
                QuantityOnHand = product.QuantityOnHand,
                QuantityReserved = product.QuantityReserved,
                QuantityAvailable = product.QuantityAvailable,
                CreatedAt = product.CreatedAt
            });
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = request.Name;
            product.Barcode = request.Barcode;
            product.Brand = request.Brand;
            product.Application = request.Application;
            product.Reference = request.Reference;
            product.CostPrice = request.CostPrice;
            product.SellPrice = request.SellPrice;
            product.MinStockLevel = request.MinStockLevel;
            product.TargetStockDays = request.TargetStockDays;
            
            // Note: Usually we don't update stock quantity here directly if we have proper stock movement entries,
            // but for a simple system, allowing manual override is fine.
            product.QuantityOnHand = request.QuantityOnHand;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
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

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
