using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Sigma.Auth.Services.RabbitMQSender;
using Sigma.Contracts;
using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Services.Interfaces;

namespace Sigma.ShoppingCart.Controllers
{
    [Route("api/shoppingcart")]
    [ApiController]
    [Authorize]
    public class ShoppingCartController : ControllerBase
    {
        private ICartServices _cartServices;
        private readonly IConfiguration _configuration;
        private readonly IRabbitMQCartSender _rabbitMQCartSender;

        public ShoppingCartController(ICartServices cartServices, IMapper mapper, IConfiguration configuration, IRabbitMQCartSender rabbitMQCartSender)
        {
            _cartServices = cartServices;
            _rabbitMQCartSender = rabbitMQCartSender;
            _configuration = configuration;
        }

        [HttpPost("UpsertShoppingCart")]
        public async Task<IActionResult> UpsertShoppingCart(UpsertCartDto upsertCartDto)
        {
            var result = await _cartServices.UpsertShoppingCart(upsertCartDto);

            if (result <= 0)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<int>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = result
                });
            }
        }

        [HttpGet("GetCartHeader/{id}")]
        public async Task<IActionResult> GetCartHeader(int id)
        {
            var result = await _cartServices.GetCartHearder(id);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartHeaderDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
        }

        [HttpGet("GetCartHeaderByUserId/{userId}")]
        public async Task<IActionResult> GetCartHeaderByUserId(string userId)
        {
            var result = await _cartServices.GetCartHearderByUserId(userId);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartHeaderDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
        }

        [HttpGet("GetCartDetails/{id}")]
        public async Task<IActionResult> GetCartDetails(int id)
        {
            var result = await _cartServices.GetCartDetails(id);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartDetailsDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
        }

        [HttpGet("GetCartDetailsByHeaderIdBasic/{id}")]
        public async Task<IActionResult> GetCartDetailsByHeaderIdBasic(int id)
        {
            var result = await _cartServices.GetCartDetailsByHeaderIdBasic(id);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<List<CartDetailsDto>>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = result.Count()
                });
            }
        }

        [HttpGet("GetCartForUser")]
        public async Task<IActionResult> GetCartForUser([FromQuery] string userId)
        {
            var result = await _cartServices.GetCartForUser(userId);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartDetailsForUserDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = result.CartDetailsWithProductDto.Count()
                });
            }
        }

        [HttpGet("GetCartDetailsByHeaderId")]
        public async Task<IActionResult> GetCartDetailsByHeaderId([FromQuery] int headerId)
        {
            var result = await _cartServices.GetCartDetailsByHeaderId(headerId);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartDetailsForUserDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = result.CartDetailsWithProductDto.Count()
                });
            }
        }

        [HttpGet("GetCartDetailsByHeaderIdForOrder")]
        public async Task<IActionResult> GetCartDetailsByHeaderIdForOrder([FromQuery] int headerId)
        {
            var result = await _cartServices.GetCartDetailsByHeaderIdForOrder(headerId);

            if (result == null)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<CartDetailsForUserDto>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = result.CartDetailsWithProductDto.Count()
                });
            }
        }


        [HttpDelete("DeleteShoppingCart/{id}")]
        public async Task<IActionResult> DeleteShoppingCart(int id)
        {
            var result = await _cartServices.DeleteShoppingCart(id);

            if (!result)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<bool>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
        }

        [HttpDelete("DeleteUserShoppingCart/{userId}")]
        public async Task<IActionResult> DeleteUserShoppingCart(string userId)
        {
            var result = await _cartServices.DeleteUserShoppingCart(userId);

            if (!result)
            {
                return BadRequest(new APIResponse<int>
                {
                    Data = 0,
                    Message = "Failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<bool>
                {
                    Data = result,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
        }

        [HttpPost("EmailShoppingCart")]
        public async Task<IActionResult> EmailShoppingCart(CartDetailsForUserDto cartDto)
        {
            //RabbitMQ
            string queueName = _configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue")!;
            bool sent = await _rabbitMQCartSender.SendMessage(cartDto, queueName);
            
            if (!sent)
            {
                return BadRequest(new APIResponse<string>{
                    Data = null,
                    Message = "failed",
                    Success = false,
                    TotalCount = 0
                });
            }
            else
            {
                return Ok(new APIResponse<string>
                {
                    Data = "",
                    Message = "Success",
                    Success = true,
                    TotalCount = cartDto.CartDetailsWithProductDto.Count()
                });
            }
        }
    }
}
