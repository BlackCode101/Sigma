using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sigma.Contracts;
using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Services.Interfaces;

namespace Sigma.Products.Controllers
{
    [Route("api/product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct(AddProductDTO addProductDTO)
        {
            int add = await _productService.Create(addProductDTO);

            if (add > 0)
            {
                return Ok(new APIResponse<AddProductDTO>
                {
                    Data = addProductDTO,
                    Success = true,
                    TotalCount = 1,
                    Message = "Product added successfully."
                });
            }
            else
            {
                return BadRequest(new APIResponse<AddProductDTO>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 1,
                    Message = "An error has occured while adding the new product."
                });
            }
        }

        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(UpdateProductDTO updateProductDTO)
        {
            int add = await _productService.Update(updateProductDTO);

            if (add > 0)
            {
                return Ok(new APIResponse<UpdateProductDTO>
                {
                    Data = updateProductDTO,
                    Success = true,
                    TotalCount = 1,
                    Message = "Product updated successfully."
                });
            }
            else
            {
                return BadRequest(new APIResponse<UpdateProductDTO>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 1,
                    Message = "An error has occured while updating the product."
                });
            }
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            int del = await _productService.Delete(id);

            if (del > 0)
            {
                return Ok(new APIResponse<int>
                {
                    Data = id,
                    Success = true,
                    TotalCount = 1,
                    Message = "Product deleted successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<int>
                {
                    Data = 0,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while deleting the product."
                });
            }
        }

        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var prod = await _productService.GetProductById(id);

            if (prod != null)
            {
                return Ok(new APIResponse<ProductDetailsDTO>
                {
                    Data = prod,
                    Success = true,
                    TotalCount = 1,
                    Message = "Product fetched successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<ProductDetailsDTO>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while fetching the product."
                });
            }
        }

        [HttpGet("GetProductsByIds")]
        public async Task<IActionResult> GetProductsByIds([FromQuery] string ids)
        {
            var idList = ids.Split(',').Select(int.Parse).ToList();
            var prodList = await _productService.GetProductsByIds(idList);
            if (prodList != null)
            {
                return Ok(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = prodList,
                    Success = true,
                    TotalCount = prodList.Count(),
                    Message = "Products fetched successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while fetching the products."
                });
            }

        }

        [HttpPost("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts(QueryDTO queryDTO)
        {
            var prodList = await _productService.GetAllProducts(queryDTO);

            if (prodList != null)
            {
                return Ok(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = prodList,
                    Success = true,
                    TotalCount = prodList.Count(),
                    Message = "Products fetched successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while fetching the products."
                });
            }
        }

        [HttpGet("GetProductByName/{name}")]
        public async Task<IActionResult> GetProductByName(string name)
        {
            var prodList = await _productService.GetProductByName(name);

            if (prodList != null)
            {
                return Ok(new APIResponse<List<ProductDetailsDTO>>
                {
                    Data = prodList,
                    Success = true,
                    TotalCount = prodList.Count(),
                    Message = "Products fetched successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<List<ProductDetailsDTO>>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while fetching the products."
                });
            }
        }

        [HttpPost("SearchProduct")]
        public async Task<IActionResult> SearchProduct(SearchProductDTO searchProductDTO)
        {
            var prodList = await _productService.SearchProduct(searchProductDTO);

            if (prodList != null)
            {
                return Ok(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = prodList,
                    Success = true,
                    TotalCount = prodList.Count(),
                    Message = "Products fetched successfully."
                });
            }
            else
            {
                return NotFound(new APIResponse<List<ProductShortDetaisDTO>>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 0,
                    Message = "An error has occured while fetching the products."
                });
            }
        }
    }
}
