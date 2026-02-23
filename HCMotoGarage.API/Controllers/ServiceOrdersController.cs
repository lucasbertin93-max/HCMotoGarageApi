using HCMotoGarage.API.Data;
using HCMotoGarage.API.Domain;
using HCMotoGarage.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HCMotoGarage.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServiceOrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceOrderResponse>>> GetServiceOrders([FromQuery] string? status)
        {
            var query = _context.ServiceOrders
                .Include(so => so.Client)
                .Include(so => so.Vehicle)
                .Include(so => so.Items)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(so => so.Status == status);
            }

            var orders = await query.OrderByDescending(so => so.OpenedAt).ToListAsync();

            return Ok(orders.Select(MapToResponse));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceOrderResponse>> GetServiceOrder(int id)
        {
            var order = await _context.ServiceOrders
                .Include(so => so.Client)
                .Include(so => so.Vehicle)
                .Include(so => so.Items)
                .FirstOrDefaultAsync(so => so.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return MapToResponse(order);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceOrderResponse>> CreateServiceOrder(CreateServiceOrderRequest request)
        {
            var order = new ServiceOrder
            {
                ClientId = request.ClientId,
                VehicleId = request.VehicleId,
                Status = "budget", 
                OpenedAt = DateTime.UtcNow,
                Observations = request.Observations
            };

            _context.ServiceOrders.Add(order);
            await _context.SaveChangesAsync();

            // Load relations for response if they exist
            if (order.ClientId.HasValue)
                await _context.Entry(order).Reference(so => so.Client).LoadAsync();
            
            if (order.VehicleId.HasValue)
                await _context.Entry(order).Reference(so => so.Vehicle).LoadAsync();

            return CreatedAtAction(nameof(GetServiceOrder), new { id = order.Id }, MapToResponse(order));
        }

        [HttpPost("{id}/items")]
        public async Task<ActionResult<ServiceOrderResponse>> AddItem(int id, AddServiceOrderItemRequest request)
        {
            var order = await _context.ServiceOrders.Include(so => so.Items).FirstOrDefaultAsync(so => so.Id == id);
            if (order == null) return NotFound("OS not found");

            if (order.Status == "finished" || order.Status == "canceled")
            {
                return BadRequest("Cannot add items to a finalized or canceled OS");
            }

            string description = "";
            decimal unitPrice = request.UnitPrice ?? 0;

            if (request.ItemType.ToLower() == "product")
            {
                var product = await _context.Products.FindAsync(request.ItemId);
                if (product == null) return BadRequest("Product not found");

                // Check stock availability (Physical - Reserved)
                // We only block if we are actually reserving (i.e. if OS is already Approved/InProgress)
                // But for safety, let's warn or block if total available < requested
                
                // NOTE: Logic decision -> Budget doesn't reserve. But if we add to an 'In Progress' OS, we must reserve immediately.
                if (order.Status == "in_progress" || order.Status == "approved")
                {
                     if (product.QuantityAvailable < request.Quantity)
                     {
                         return BadRequest($"Insufficient stock for product '{product.Name}'. Available: {product.QuantityAvailable}");
                     }
                     
                     // Reserve immediately
                     product.QuantityReserved += request.Quantity;
                }

                description = product.Name;
                if (unitPrice == 0) unitPrice = product.SellPrice;
            }
            else if (request.ItemType.ToLower() == "service")
            {
                var service = await _context.Services.FindAsync(request.ItemId);
                if (service == null) return BadRequest("Service not found");
                
                description = service.Name;
                if (unitPrice == 0) unitPrice = service.BasePrice ?? 0;
            }
            else
            {
                return BadRequest("Invalid ItemType. Must be 'product' or 'service'");
            }

            var item = new ServiceOrderItem
            {
                ServiceOrderId = order.Id,
                ItemType = request.ItemType.ToLower(),
                ItemId = request.ItemId,
                Description = description,
                UnitPrice = unitPrice,
                Quantity = request.Quantity,
                Subtotal = unitPrice * request.Quantity
            };

            _context.ServiceOrderItems.Add(item);
            
            // Add to the in-memory collection so we can recalculate correctly
            order.Items.Add(item);

            // Recalculate Totals
            order.TotalProducts = order.Items.Where(i => i.ItemType == "product").Sum(i => i.Subtotal);
            order.TotalServices = order.Items.Where(i => i.ItemType == "service").Sum(i => i.Subtotal);
            order.TotalAmount = order.TotalProducts + order.TotalServices - order.Discount;

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(order));
        }

        [HttpDelete("{id}/items/{itemId}")]
        public async Task<IActionResult> RemoveItem(int id, int itemId)
        {
             var order = await _context.ServiceOrders.Include(so => so.Items).FirstOrDefaultAsync(so => so.Id == id);
             if (order == null) return NotFound("OS not found");

             var item = order.Items.FirstOrDefault(i => i.Id == itemId);
             if (item == null) return NotFound("Item not found");

             // If removing product from active OS, return reservation
             if (item.ItemType == "product" && (order.Status == "in_progress" || order.Status == "approved"))
             {
                 var product = await _context.Products.FindAsync(item.ItemId);
                 if (product != null)
                 {
                     product.QuantityReserved -= item.Quantity; // Release reservation
                     if (product.QuantityReserved < 0) product.QuantityReserved = 0; // Safety
                 }
             }

              _context.ServiceOrderItems.Remove(item);
              
              // Remove from in-memory collection to recalculate totals correctly
              order.Items.Remove(item);

              // Recalculate totals
              order.TotalProducts = order.Items.Where(i => i.ItemType == "product").Sum(i => i.Subtotal);
              order.TotalServices = order.Items.Where(i => i.ItemType == "service").Sum(i => i.Subtotal);
              order.TotalAmount = order.TotalProducts + order.TotalServices - order.Discount;
             await _context.SaveChangesAsync();
             
             return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateServiceOrderStatusRequest request)
        {
            var order = await _context.ServiceOrders.Include(so => so.Items).FirstOrDefaultAsync(so => so.Id == id);
            if (order == null) return NotFound();

            var oldStatus = order.Status;
            var newStatus = request.Status.ToLower();

            if (oldStatus == newStatus) return Ok();

            // Status Transition Logic
            // 1. Budget -> Approved/InProgress: Reserve Stock
            if (oldStatus == "budget" && (newStatus == "approved" || newStatus == "in_progress"))
            {
                foreach (var item in order.Items.Where(i => i.ItemType == "product"))
                {
                    var product = await _context.Products.FindAsync(item.ItemId);
                    if (product != null)
                    {
                        if (product.QuantityAvailable < item.Quantity)
                        {
                            return BadRequest($"Cannot approve OS. Insufficient stock for '{product.Name}'. Available: {product.QuantityAvailable}");
                        }
                        product.QuantityReserved += item.Quantity;
                    }
                }
            }
            
            // 2. Budget -> Canceled: Mark as Budget Canceled (to stay in Budget list)
            else if (oldStatus == "budget" && newStatus == "canceled")
            {
                 order.Status = "budget_canceled";
                 order.FinishedAt = DateTime.UtcNow;
            }

            // 3. Approved/InProgress -> Finished: Deduct Stock (Review Reservation)
            else if ((oldStatus == "approved" || oldStatus == "in_progress") && newStatus == "finished")
            {
                foreach (var item in order.Items.Where(i => i.ItemType == "product"))
                {
                    var product = await _context.Products.FindAsync(item.ItemId);
                    if (product != null)
                    {
                        // Remove from Reserved
                        product.QuantityReserved -= item.Quantity; 
                        // Remove from Physical (Baixa definitiva)
                        product.QuantityOnHand -= item.Quantity;

                        if (product.QuantityReserved < 0) product.QuantityReserved = 0;
                        if (product.QuantityOnHand < 0) product.QuantityOnHand = 0;
                    }
                }
                order.FinishedAt = DateTime.UtcNow;
            }

            // 3. Approved/InProgress -> Canceled: Release Reservation
            else if ((oldStatus == "approved" || oldStatus == "in_progress") && newStatus == "canceled")
            {
                 foreach (var item in order.Items.Where(i => i.ItemType == "product"))
                {
                    var product = await _context.Products.FindAsync(item.ItemId);
                    if (product != null)
                    {
                        product.QuantityReserved -= item.Quantity;
                         if (product.QuantityReserved < 0) product.QuantityReserved = 0;
                    }
                }
            }

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Status updated from {oldStatus} to {newStatus}" });
        }

        [HttpPut("{id}/details")]
        public async Task<IActionResult> UpdateDetails(int id, UpdateServiceOrderDetailsRequest request)
        {
            var order = await _context.ServiceOrders.FindAsync(id);
            if (order == null) return NotFound();

            if (request.ClientId.HasValue)
            {
                order.ClientId = request.ClientId.Value;
            }
            if (request.VehicleId.HasValue)
            {
                order.VehicleId = request.VehicleId.Value;
            }
            if (request.Observations != null)
            {
                order.Observations = request.Observations;
            }
            if (request.TechnicalReport != null)
            {
                order.TechnicalReport = request.TechnicalReport;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Details updated successfully" });
        }

        [HttpPost("{id}/finish")]
        public async Task<IActionResult> FinishOrder(int id, [FromBody] PasswordRequest request)
        {
            if (request.Password != "1234") return Unauthorized(new { message = "Senha inválida." });

            var order = await _context.ServiceOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            if (order.Status == "finished") return BadRequest(new { message = "O.S. já está finalizada." });

            // Deduct Stock
            foreach (var item in order.Items.Where(i => i.ItemType == "product"))
            {
                var product = await _context.Products.FindAsync(item.ItemId);
                if (product != null)
                {
                    // Remove from Reserved (it was reserved when Approved)
                    product.QuantityReserved -= item.Quantity;
                    // Deduct from Physical Stock
                    product.QuantityOnHand -= item.Quantity;

                    if (product.QuantityReserved < 0) product.QuantityReserved = 0;
                    if (product.QuantityOnHand < 0) product.QuantityOnHand = 0;
                }
            }

            order.Status = "finished";
            order.FinishedAt = DateTime.UtcNow;

            // Recalculate totals from items to ensure consistency
            var totalProducts = order.Items.Where(i => i.ItemType == "product").Sum(i => i.Subtotal);
            var totalServices = order.Items.Where(i => i.ItemType == "service").Sum(i => i.Subtotal);
            var calculatedTotal = totalProducts + totalServices - order.Discount;

            // Update stored values for consistency
            order.TotalProducts = totalProducts;
            order.TotalServices = totalServices;
            order.TotalAmount = calculatedTotal;

            // Log
            _context.ServiceOrderLogs.Add(new ServiceOrderLog
            {
                ServiceOrderId = order.Id,
                Action = "Finish",
                User = "Admin",
                Details = $"O.S. finalizada. Valor Total: {calculatedTotal:C}",
                Timestamp = DateTime.UtcNow
            });

            // Auto-create Financial Transaction (income)
            _context.FinancialTransactions.Add(new FinancialTransaction
            {
                Type = "income",
                Category = "service_order",
                Description = $"Ordem de Serviço #{order.Id}",
                Amount = calculatedTotal,
                PaymentMethod = request.PaymentMethod,
                ReferenceId = order.Id,
                ReferenceType = "service_order",
                Date = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "O.S. finalizada com sucesso." });
        }

        [HttpPost("{id}/reopen")]
        public async Task<IActionResult> ReopenOrder(int id, [FromBody] PasswordRequest request)
        {
            if (request.Password != "1234") return Unauthorized(new { message = "Senha inválida." });

            var order = await _context.ServiceOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            if (order.Status != "finished") return BadRequest(new { message = "O.S. não está finalizada." });

            // Reverse Stock Deduction
            foreach (var item in order.Items.Where(i => i.ItemType == "product"))
            {
                var product = await _context.Products.FindAsync(item.ItemId);
                if (product != null)
                {
                    // Add back to Physical Stock
                    product.QuantityOnHand += item.Quantity;
                    // Add back to Reserved (since it's open again)
                    product.QuantityReserved += item.Quantity;
                }
            }

            order.Status = "approved"; // Reopen to Approved state
            order.FinishedAt = null;

            // Log
            _context.ServiceOrderLogs.Add(new ServiceOrderLog
            {
                ServiceOrderId = order.Id,
                Action = "Reopen",
                User = "Admin",
                Details = "O.S. reaberta para ajustes.",
                Timestamp = DateTime.UtcNow
            });

            // Remove auto-generated financial transaction
            var financialEntry = await _context.FinancialTransactions
                .FirstOrDefaultAsync(f => f.ReferenceId == order.Id && f.ReferenceType == "service_order");
            if (financialEntry != null)
                _context.FinancialTransactions.Remove(financialEntry);

            await _context.SaveChangesAsync();
            return Ok(new { message = "O.S. reaberta com sucesso." });
        }

        public class PasswordRequest
        {
            public string Password { get; set; } = string.Empty;
            public string? PaymentMethod { get; set; }
        }


        private static ServiceOrderResponse MapToResponse(ServiceOrder order)
        {
            // Calculate totals from Items to ensure consistency
            // Handle potentially null Items list if not included (though controller includes them)
            var items = order.Items ?? new List<ServiceOrderItem>();
            var totalProducts = items.Where(i => i.ItemType == "product").Sum(i => i.Subtotal);
            var totalServices = items.Where(i => i.ItemType == "service").Sum(i => i.Subtotal);
            var totalAmount = totalProducts + totalServices - order.Discount;

            return new ServiceOrderResponse
            {
                Id = order.Id,
                ClientId = order.ClientId,
                ClientName = order.Client?.FullName,
                VehicleId = order.VehicleId,
                VehicleModel = order.Vehicle?.Model,
                Status = order.Status,
                OpenedAt = order.OpenedAt,
                FinishedAt = order.FinishedAt,
                TotalProducts = totalProducts,
                TotalServices = totalServices,
                Discount = order.Discount,
                TotalAmount = totalAmount,
                Observations = order.Observations,
                TechnicalReport = order.TechnicalReport,
                Items = items.Select(i => new ServiceOrderItemResponse
                {
                    Id = i.Id,
                    ItemType = i.ItemType,
                    ItemId = i.ItemId,
                    Description = i.Description,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    Subtotal = i.Subtotal
                }).ToList()
            };
        }
    }
}
