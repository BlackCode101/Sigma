using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sigma.Orders.Application.DTOs;
using Sigma.Orders.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Sigma.Contracts;

namespace Sigma.Orders.Controllers
{
    [Route("api/Order")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("AddOrder")]
        public async Task<IActionResult> AddOrder(AddOrderDTO orderDTO)
        {
            var result = await _orderService.AddOrder(orderDTO);

            if (result <= 0)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<int>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result,
                });
            }
        }

        [HttpPut("UpdateOrder")]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDTO orderDTO)
        {
            var result = await _orderService.UpdateOrder(orderDTO);

            if (result <= 0)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<int>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result,
                });
            }
        }

        [HttpDelete("DeleteOrder")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            var result = await _orderService.DeleteOrder(orderId);

            if (result <= 0)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<int>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result,
                });
            }
        }

        [HttpGet("GetOrderByOrderId/{orderId}")]
        public async Task<IActionResult> GetOrderByOrderId(int orderId)
        {
            var result = await _orderService.GetOrderById(orderId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = 1,
                });
            }
        }

        [HttpGet("GetOrderByHeaderId/{headerId}")]
        public async Task<IActionResult> GetOrderByHeaderId(int headerId)
        {
            var result = await _orderService.GetOrderByHeaderId(headerId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = 1,
                });
            }
        }

        [HttpGet("GetOrderByUserId/{userId}")]
        public async Task<IActionResult> GetOrderByUserId(string userId)
        {
            var result = await _orderService.GetOrderByUserId(userId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = 1,
                });
            }
        }

        [HttpGet("GetOrderDetailById")]
        public async Task<IActionResult> GetOrderDetailById([FromQuery] int orderId)
        {
            var result = await _orderService.GetOrderDetailById(orderId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result.CartDetailsForUserDto.CartDetailsWithProductDto.Count(),
                });
            }
        }

        [HttpGet("GetOrderDetailsByHeaderId")]
        public async Task<IActionResult> GetOrderDetailsByHeaderId([FromQuery] int headerId)
        {
            var result = await _orderService.GetOrderDetailsByHeaderId(headerId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result.CartDetailsForUserDto.CartDetailsWithProductDto.Count(),
                });
            }
        }

        [HttpGet("GetOrderDetailsByUserId")]
        public async Task<IActionResult> GetOrderDetailsByUserId([FromQuery] string userId)
        {
            var result = await _orderService.GetOrderDetailsByUserId(userId);

            if (result == null)
            {
                return BadRequest(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0,
                });
            }
            else
            {
                return Ok(new APIResponse<OrderDetailsWithCartDTO>
                {
                    Data = result,
                    Message = "success",
                    Success = false,
                    TotalCount = result.CartDetailsForUserDto.CartDetailsWithProductDto.Count(),
                });
            }
        }
    }
}
