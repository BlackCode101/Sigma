using AutoMapper;
using Sigma.Contracts;
using Sigma.Orders.Application.DTOs;
using Sigma.Orders.Infrastructure.Data.Models;
using Sigma.Orders.Infrastructure.Repository.Interfaces;
using Sigma.Orders.Infrastructure.Services.Interfaces;
using Sigma.Orders.RabbitMQOrderSender;

namespace Sigma.Orders.Infrastructure.Services.Implementation
{
    public class OrderService : IOrderService
    {
        private IOrderRepository _orderRepository;
        private IMapper _mapper;
        private ICartClient _cartClient;
        private readonly IConfiguration _configuration;
        private readonly IRabbitMQOrderSender _rabbitMQOrderSender;
        public OrderService(IOrderRepository orderRepository, IMapper mapper, ICartClient cartClient,IConfiguration configuration, IRabbitMQOrderSender rabbitMQOrderSender)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _cartClient = cartClient;
            _configuration= configuration;
            _rabbitMQOrderSender = rabbitMQOrderSender;
        }

        public async Task<int> AddOrder(AddOrderDTO orderdto)
        {
            try
            {
                Order order = _mapper.Map<Order>(orderdto);
                var rec = await _orderRepository.AddOrder(order);

                OrderDTO dto = _mapper.Map<OrderDTO>(order);

                //RabbitMQ
                var exchangeName = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic");
                await _rabbitMQOrderSender.SendMessage(dto, exchangeName);
                return rec;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<int> UpdateOrder(UpdateOrderDTO orderDto)
        {
            var orderDb = await _getOrderById(orderDto.Id);
            if (orderDb == null)
            {
                return 0;
            }
            else
            {
                _mapper.Map(orderDto, orderDb);
                return await _orderRepository.UpdateOrder(orderDb);
            }
        }
        public async Task<int> DeleteOrder(int orderId)
        {
            return await _orderRepository.DeleteOrder(orderId);
        }

        public async Task<Order?> _getOrderById(int orderId)
        {
            return await _orderRepository.GetOrderById(orderId);
        }

        public async Task<OrderDTO?> GetOrderById(int orderId)
        {
            return _mapper.Map<OrderDTO>(await _orderRepository.GetOrderById(orderId));
        }

        public async Task<OrderDTO?> GetOrderByHeaderId(int headerId)
        {
            return _mapper.Map<OrderDTO>(await _orderRepository.GetOrderByHeaderId(headerId));
        }

        public async Task<OrderDTO?> GetOrderByUserId(string userId)
        {
            return _mapper.Map<OrderDTO>(await _orderRepository.GetOrderByUserId(userId));
        }

        public async Task<OrderDetailsWithCartDTO?> GetOrderDetailById(int orderId)
        {
            var orderDb = await _orderRepository.GetOrderById(orderId);
            if (orderDb == null)
            {
                return null;
            }
            var headerId = orderDb.CartHeaderId;
            var cartDetails = await _cartClient.GetCartDetails(headerId);
            var orderDto = _mapper.Map<OrderDTO>(orderDb);

            var orderdetailsWithCartDto = new OrderDetailsWithCartDTO
            {
                Order = orderDto,
                CartDetailsForUserDto = cartDetails
            };

            return orderdetailsWithCartDto;
        }

        public async Task<OrderDetailsWithCartDTO?> GetOrderDetailsByHeaderId(int headerId)
        {
            var orderDb = await _orderRepository.GetOrderByHeaderId(headerId);
            if (orderDb == null)
            {
                return null;
            }
             
            var cartDetails = await _cartClient.GetCartDetails(headerId);
            var orderDto = _mapper.Map<OrderDTO>(orderDb);

            var orderdetailsWithCartDto = new OrderDetailsWithCartDTO
            {
                Order = orderDto,
                CartDetailsForUserDto = cartDetails
            };

            return orderdetailsWithCartDto;
        }

        public async Task<OrderDetailsWithCartDTO?> GetOrderDetailsByUserId(string userId)
        {
            var orderDb = await _orderRepository.GetOrderByUserId(userId);
            if (orderDb == null)
            {
                return null;
            }
            var headerId = orderDb.CartHeaderId;
            var cartDetails = await _cartClient.GetCartDetails(headerId);
            var orderDto = _mapper.Map<OrderDTO>(orderDb);

            var orderdetailsWithCartDto = new OrderDetailsWithCartDTO
            {
                Order = orderDto,
                CartDetailsForUserDto = cartDetails
            };

            return orderdetailsWithCartDto;
        }
    }
}
