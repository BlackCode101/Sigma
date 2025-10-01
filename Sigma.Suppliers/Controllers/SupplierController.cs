using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sigma.Suppliers.Application.DTOs;
using Sigma.Suppliers.Infrastructure.Services.Interfaces;

namespace Sigma.Suppliers.Controllers
{
    [Route("api/supplier")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }
        

        [HttpPost("AddSupplier")]
        public async Task<IActionResult> AddSupplier(AddSupplierDTO addSupplierDTO)
        {
            int add = await _supplierService.Create(addSupplierDTO);

            if (add > 0)
            {
                return Ok(new APIResponse<AddSupplierDTO>
                {
                    Data = addSupplierDTO,
                    Success = true,
                    TotalCount = 1,
                    Message = "success."
                });
            }
            else
            {
                return BadRequest(new APIResponse<AddSupplierDTO>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 1,
                    Message = "fail."
                });
            }
        }

        [HttpPut("UpdateSupplier")]
        public async Task<IActionResult> UpdateSupplier(UpdateSupplierDTO updateSupplierDTO)
        {
            int add = await _supplierService.Update(updateSupplierDTO);

            if (add > 0)
            {
                return Ok(new APIResponse<UpdateSupplierDTO>
                {
                    Data = updateSupplierDTO,
                    Success = true,
                    TotalCount = 1,
                    Message = "success."
                });
            }
            else
            {
                return BadRequest(new APIResponse<UpdateSupplierDTO>
                {
                    Data = null,
                    Success = false,
                    TotalCount = 1,
                    Message = "fail."
                });
            }
        }

        [HttpDelete("DeleteSupplier/{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            int del = await _supplierService.Delete(id);

            if (del > 0)
            {
                return Ok(new APIResponse<int>
                {
                    Data = id,
                    Success = true,
                    TotalCount = 1,
                    Message = "success."
                });
            }
            else
            {
                return NotFound(new APIResponse<int>
                {
                    Data = 0,
                    Success = false,
                    TotalCount = 0,
                    Message = "fail."
                });
            }
        }

        [HttpGet("GetAllSuppliers")]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var supList = await _supplierService.GetAllSuppliers();
            if (supList.Count() > 0)
            {
                return Ok(new APIResponse<List<SupplierDetailsDTO>>
                {
                    Data = supList,
                    Message = "Success",
                    Success = true,
                    TotalCount = supList.Count()
                });
            }
            else
            {
              return  BadRequest(new APIResponse<List<SupplierDetailsDTO>> 
                {
                    Data=null,
                    Message ="Fail",
                    Success = false,
                    TotalCount=0,
                });
            }
        }

        [HttpGet("GetAllSuppliersBasic")]
        public async Task<IActionResult> GetAllSuppliersBasic()
        {
            var supList = await _supplierService.GetAllSuppliersBasic();
            if (supList.Count() > 0)
            {
                return Ok(new APIResponse<List<SupplierBasicDetailsDTO>>
                {
                    Data = supList,
                    Message = "Success",
                    Success = true,
                    TotalCount = supList.Count()
                });
            }
            else
            {
                return BadRequest(new APIResponse<List<SupplierBasicDetailsDTO>>
                {
                    Data = null,
                    Message = "Fail",
                    Success = false,
                    TotalCount = 0,
                });
            }
        }

        [HttpGet("GeSupplierById/{id}")]
        public async Task<IActionResult> GeSupplierById(int id)
        {
            var sup = await _supplierService.GetSupplierById(id);
            if (sup !=null)
            {
                return Ok(new APIResponse<SupplierDetailsDTO>
                {
                    Data = sup,
                    Message = "Success",
                    Success = true,
                    TotalCount = 1
                });
            }
            else
            {
                return BadRequest(new APIResponse<SupplierBasicDetailsDTO>
                {
                    Data = null,
                    Message = "Fail",
                    Success = false,
                    TotalCount = 0,
                });
            }
        }

        [HttpGet("GeSuppliersByIdsBasic")]
        public async Task<IActionResult> GeSuppliersByIdsBasic([FromQuery] string ids)
        {
            var idList = ids.Split(',').Select(int.Parse).ToList();

            var sup = await _supplierService.GetSuppliersByIdsBasicAsync(idList);
            if (sup != null)
            {
                return Ok(new APIResponse<List<SupplierBasicDetailsDTO>>
                {
                    Data = sup,
                    Message = "Success",
                    Success = true,
                    TotalCount = sup.Count()
                });
            }
            else
            {
                return BadRequest(new APIResponse<SupplierBasicDetailsDTO>
                {
                    Data = null,
                    Message = "Fail",
                    Success = false,
                    TotalCount = 0,
                });
            }
        }

        [HttpGet("GeSuppliersByIds")]
        public async Task<IActionResult> GeSuppliersByIds([FromQuery] string ids)
        {
            var idList = ids.Split(',').Select(int.Parse).ToList();
            var sup = await _supplierService.GetSuppliersByIdsAsync(idList);
            if (sup != null)
            {
                return Ok(new APIResponse<List<SupplierDetailsDTO>>
                {
                    Data = sup,
                    Message = "Success",
                    Success = true,
                    TotalCount = sup.Count()
                });
            }
            else
            {
                return BadRequest(new APIResponse<SupplierDetailsDTO>
                {
                    Data = null,
                    Message = "Fail",
                    Success = false,
                    TotalCount = 0,
                });
            }
        }
    }
}
