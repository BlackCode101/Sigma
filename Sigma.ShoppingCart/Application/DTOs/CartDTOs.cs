using Sigma.Contracts;
using Sigma.ShoppingCart.Infrastructure.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.ShoppingCart.Application.DTOs
{
    public class APIResponse<T>
    {
        public T? Data { get; set; }
        public string Message { get; set; } = "";
        public int TotalCount { get; set; }
        public bool Success { get; set; }
    }

    //shifted to contracts.common
    //public class CartHeaderDto
    //{
    //    [Key]
    //    public int CartHeaderId { get; set; }
    //    public string? UserId { get; set; }
    //    public string? CouponCode { get; set; } = "";
    //    public double? Discount { get; set; } = 0;
    //    public decimal? CartTotal { get; set; } = 0;
    //}

    public class CartDetailsDto
    {
        [Key]
        public int CartDetailsId { get; set; }
        public int CartHeaderId { get; set; }
        public bool OrderPlaced { get; set; }
        //public CartHearder? CartHearder { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        //public ProductDTO? ProductDTO { get; set; }
    }

    //shifted to contracts.common
    //public class CartDetailsWithProductDto
    //{
    //    [Key]
    //    public int CartDetailsId { get; set; }
    //    public int CartHeaderId { get; set; }
    //    public int ProductId { get; set; }
    //    public int Count { get; set; }
    //    public ProductShortDetaisDTO? ProductDTO { get; set; }
    //}

    //shifted to contracts.common
    //public class CartDetailsForUserDto
    //{
    //    public CartHeaderDto? CartHeaderDto { get; set; }
    //    public List<CartDetailsWithProductDto>? CartDetailsWithProductDto { get; set; }
    //}

    public class UpsertCartDto
    {
        public CartHeaderDto? CartHeaderDto { get; set; }
        public List<CartDetailsDto>? CartDetailsListDto { get; set; }
    }
}
