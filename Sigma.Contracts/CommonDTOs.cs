using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.Contracts
{
    public interface ISupplierClient
    {
        Task<IReadOnlyList<SupplierShortDTO>> GetSuppliersByIdsBasicAsync(IEnumerable<int> ids);
        Task<SupplierShortDTO> GetSupplierByIdBasicAsync(int id);

        Task<IReadOnlyList<SupplierDTO>> GetSuppliersByIdsAsync(IEnumerable<int> ids);
    }

    public interface IProductClient
    {
        Task<List<ProductShortDetaisDTO>> GetProductDetails(List<int> ids);
    }

    public interface ICartClient
    {
        Task<CartDetailsForUserDto> GetCartDetails(int headerId);
    }

    public class ProductDTO
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Description { get; set; } = "";
        public string Specifications { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; } = 0;
        [Required]
        public int SupplierId { get; set; }
        public string ImageURL { get; set; } = "";
    }

    public class ProductShortDetaisDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public decimal Price { get; set; } = 0;
        public string Description { get; set; } = "";
        public int? SupplierId { get; set; } 
        public string SupplierName { get; set; } = "";
        public string ImageURL { get; set; } = "";
    }

    public class SupplierDTO
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string? Details { get; set; }
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string Region { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string Country { get; set; } = "";
    }

    public class SupplierShortDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class CartHeaderDto
    {
        [Key]
        public int CartHeaderId { get; set; }
        public string? UserId { get; set; }
        public string? CouponCode { get; set; } = "";
        public bool OrderPlaced { get; set; }=false;
        public double? Discount { get; set; } = 0;
        public decimal? CartTotal { get; set; } = 0;
        public string Email { get; set; }
    }

    public class CartDetailsWithProductDto
    {
        [Key]
        public int CartDetailsId { get; set; }
        public int CartHeaderId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public ProductShortDetaisDTO? ProductDTO { get; set; }
    }

    public class CartDetailsForUserDto
    {
        public CartHeaderDto? CartHeaderDto { get; set; }
        public List<CartDetailsWithProductDto>? CartDetailsWithProductDto { get; set; }
    }

    public class OrderDTO
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public int CartHeaderId { get; set; }

        [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; } = "";
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}