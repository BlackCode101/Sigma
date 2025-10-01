using AutoMapper;
using Sigma.Contracts;
using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Data.Models;
using Sigma.ShoppingCart.Infrastructure.Repository.Interfaces;
using Sigma.ShoppingCart.Infrastructure.Services.Interfaces;

namespace Sigma.ShoppingCart.Infrastructure.Services.Implementation
{
    public class CartServices : ICartServices
    {
        private ICartRepository _cartRepository;
        private IProductClient _productClient;
        private IMapper _mapper;

        public CartServices(ICartRepository cartRepository, IMapper mapper, IProductClient productClient)
        {
            _cartRepository = cartRepository;
            _mapper = mapper;
            _productClient = productClient;
        }

        public async Task<int> UpsertShoppingCart(UpsertCartDto upsertCartDto)
        {
            //cart header
            var cartHeader = _mapper.Map<CartHearder>(upsertCartDto.CartHeaderDto);
            var cartHeaderId = await _cartRepository.UpsertShoppingCartHeader(cartHeader);

            //cart details
            var cartDetailsDto = upsertCartDto.CartDetailsListDto;

            if (cartDetailsDto.Any(d => d.CartHeaderId == 0))
            {
                foreach (var detail in cartDetailsDto)
                {
                    if (detail.CartHeaderId == 0)
                    {
                        detail.CartHeaderId = cartHeaderId;
                    }
                }
            }

            var cartDetails = _mapper.Map<List<CartDetails>>(cartDetailsDto);
            return await _cartRepository.UpsertShoppingCartDetails(cartDetails);

            //loop or query to update CartHeaderId
            //cartDetailsDto = cartDetailsDto
            //    .Select(d =>
            //    {
            //        d.CartHeaderId = d.CartHeaderId == 0 ? cartHeaderId : d.CartHeaderId;
            //        return d;
            //    }).ToList();


        }

        public async Task<CartHeaderDto?> GetCartHearder(int id)
        {
            return _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearder(id));
        }

        public async Task<CartHeaderDto?> GetCartHearderByUserId(string userId)
        {
            return _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearderByUserId(userId));
        }

        public async Task<CartDetailsDto?> GetCartDetails(int id)
        {
            return _mapper.Map<CartDetailsDto>(await _cartRepository.GetCartDetails(id));
        }

        public async Task<CartHeaderDto?> GetCartHearderForOrder(int id)
        {
            return _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearderForOrder(id));
        }

        public async Task<List<CartDetailsDto>?> GetCartDetailsByHeaderIdBasic(int headerId)
        {
            return _mapper.Map<List<CartDetailsDto>>(await _cartRepository.GetCartDetailsByHeaderId(headerId));
        }

        public async Task<bool> DeleteShoppingCart(int headerId)
        {
            return await _cartRepository.DeleteShoppingCart(headerId);
        }

        public async Task<bool> DeleteUserShoppingCart(string userId)
        {
            return await _cartRepository.DeleteUserShoppingCart(userId);
        }

        public async Task<CartDetailsForUserDto> GetCartForUser(string userId)
        {
            var cartHeaderDto = _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearderByUserId(userId));
            var cartDetails = _mapper.Map<List<CartDetailsWithProductDto>>(await _cartRepository.GetCartDetailsByHeaderId(cartHeaderDto.CartHeaderId));

            var pIds = cartDetails.Select(p => p.ProductId).Distinct().ToList();
            var productsDto = await _productClient.GetProductDetails(pIds);
            decimal cartTotal = 0;

            foreach (var dto in cartDetails)
            {
                dto.ProductDTO = productsDto.FirstOrDefault(p => p.Id == dto.ProductId);
                cartTotal += (dto.Count * dto.ProductDTO.Price);
            }
            cartHeaderDto.CartTotal = cartTotal;

            var cartForUser = new CartDetailsForUserDto()
            {
                CartHeaderDto = cartHeaderDto,
                CartDetailsWithProductDto = cartDetails
            };
            return cartForUser;
        }

        public async Task<CartDetailsForUserDto> GetCartDetailsByHeaderId(int headerId)
        {
            var cartHeaderDto = _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearder(headerId));
            var cartDetails = _mapper.Map<List<CartDetailsWithProductDto>>(await _cartRepository.GetCartDetailsByHeaderId(cartHeaderDto.CartHeaderId));

            var pIds = cartDetails.Select(p => p.ProductId).Distinct().ToList();
            var productsDto = await _productClient.GetProductDetails(pIds);
            decimal cartTotal = 0;

            foreach (var dto in cartDetails)
            {
                dto.ProductDTO = productsDto.FirstOrDefault(p => p.Id == dto.ProductId);
                cartTotal += (dto.Count * dto.ProductDTO.Price);
            }
            cartHeaderDto.CartTotal = cartTotal;

            var cartForUser = new CartDetailsForUserDto()
            {
                CartHeaderDto = cartHeaderDto,
                CartDetailsWithProductDto = cartDetails
            };
            return cartForUser;
        }

        public async Task<CartDetailsForUserDto> GetCartDetailsByHeaderIdForOrder(int headerId)
        {
            var cartHeaderDto = _mapper.Map<CartHeaderDto>(await _cartRepository.GetCartHearderForOrder(headerId));
            var cartDetails = _mapper.Map<List<CartDetailsWithProductDto>>(await _cartRepository.GetCartDetailsByHeaderId(cartHeaderDto.CartHeaderId));

            var pIds = cartDetails.Select(p => p.ProductId).Distinct().ToList();
            var productsDto = await _productClient.GetProductDetails(pIds);
            decimal cartTotal = 0;

            foreach (var dto in cartDetails)
            {
                dto.ProductDTO = productsDto.FirstOrDefault(p => p.Id == dto.ProductId);
                cartTotal += (dto.Count * dto.ProductDTO.Price);
            }
            cartHeaderDto.CartTotal = cartTotal;

            var cartForUser = new CartDetailsForUserDto()
            {
                CartHeaderDto = cartHeaderDto,
                CartDetailsWithProductDto = cartDetails
            };
            return cartForUser;
        }
    }
}
