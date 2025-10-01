using System.ComponentModel.DataAnnotations;

namespace Sigma.Products.Application.DTOs
{
    public class APIResponse<T>
    {
        public T? Data { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }

    public class AddProductDTO
    {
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

    public class UpdateProductDTO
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

    public class ProductDetailsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Description { get; set; } = "";
        public string Specifications { get; set; } = "";
        public decimal Price { get; set; } = 0;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = "";
        public string ImageURL { get; set; } = "";
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    //public class ProductShortDetaisDTO
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; } = "";
    //    public string Brand { get; set; } = "";
    //    public string Model { get; set; } = "";
    //    public decimal Price { get; set; } = 0;
    //    public string Description { get; set; } = "";
    //    public int SupplierId { get; set; }
    //    public string SupplierName { get; set; } = "";
    //    public string ImageURL { get; set; } = "";
    //}

    public class QueryDTO
    {
        public int pageIndex { get; set; } = 0;
        public int pageSize { get; set; } = 10;
        public string q { get; set; } = "";
    }

    public class SearchProductDTO
    {
        public string name { get; set; } = "";
        public string brand { get; set; } = "";
        public string model { get; set; } = "";
        public string others { get; set; } = "";
        public int pageIndex { get; set; } = 0;
        public int pageSize { get; set; } = 10;
    }
}
