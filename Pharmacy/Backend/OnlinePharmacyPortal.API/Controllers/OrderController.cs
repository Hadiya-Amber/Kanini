using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Services.Interfaces;
using System.Security.Claims;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ✅ GET: api/Order
        [HttpGet]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<ActionResult<IEnumerable<OrderReadDto>>> GetAll()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (role == "Admin")
            {
                var allOrders = await _orderService.GetAllAsync();
                return Ok(allOrders);
            }
            else
            {
                var myOrders = await _orderService.GetByUserIdAsync(userId);
                return Ok(myOrders);
            }
        }

        // ✅ GET: api/Order/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<ActionResult<OrderReadDto>> GetById(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound(new { Message = "Order not found." });

            // Only allow customers to view their own orders
            if (role == "Customer" && order.UserId != userId)
                return Forbid();

            return Ok(order);
        }

        // ✅ POST: api/Order
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult> Create(OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (!dto.PrescriptionId.HasValue)
                return BadRequest(new { Message = "PrescriptionId is required." });

            var createdOrder = await _orderService.CreateAsync(dto, userId);

            return Ok(new
            {
                Message = "Order placed successfully!",
                Order = createdOrder
            });
        }

        // ❌ DELETE: Customers cannot delete orders directly
        [HttpDelete("{id}")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult> Delete(int id)
        {
            return BadRequest(new { Message = "Orders cannot be deleted directly. Use cancellation request." });
        }

        // ✅ PUT: api/Order/{id}/status (Admin only)
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus newStatus)
        {
            var role = "Admin";
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _orderService.UpdateOrderStatusAsync(id, newStatus, adminId, role);

            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        // ✅ POST: api/Order/{id}/request-cancellation (Customer requests)
        [HttpPost("{id}/request-cancellation")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RequestCancellation(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _orderService.RequestCancellationAsync(id, userId);

            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        // ✅ POST: api/Order/{id}/approve-cancellation (Admin approves)
        [HttpPost("{id}/approve-cancellation")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveCancellation(int id)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _orderService.ApproveCancellationAsync(id, adminId);

            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }
    }
}
