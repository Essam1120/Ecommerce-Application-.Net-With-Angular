using AutoMapper;
using Ecom.Api.Helper;
using Ecom.Core.DTO;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        public ProductController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var prouducts = await _unitOfWork.ProductRepository
                    .GetAllAsync(x=>x.Category, x=>x.Photos);
                var result=mapper.Map<List<ProductDto>>(prouducts);
                if (prouducts is null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("get-by/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var prouduct = await _unitOfWork.ProductRepository
                    .GetByIdAsync(id,x => x.Category, x => x.Photos);
                var result = mapper.Map<ProductDto>(prouduct);
                if (prouduct is null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
                
        [HttpPost("Add-Product")]
        public async Task<IActionResult> AddProduct(AddProductDto productDto)
        {
            try
            {
                await _unitOfWork.ProductRepository.AddAsync(productDto);
                return Ok(new ResponseApi(200));

            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseApi(400,ex.Message));
            }
        }
        [HttpPut("Update-Product")]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto productDto)
        {
            try
            {
                await _unitOfWork.ProductRepository.UpdateAsync(productDto);
                return Ok(new ResponseApi(200));

            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseApi(400, ex.Message));
            }
        }
        [HttpDelete("Delete-Product")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product=await _unitOfWork.ProductRepository.GetByIdAsync(id,x=>x.Category,x=>x.Photos);
                await _unitOfWork.ProductRepository.DeleteAsync(product);
                
                return Ok(new ResponseApi(200));

            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseApi(400, ex.Message));
            }
        }


    }
}
