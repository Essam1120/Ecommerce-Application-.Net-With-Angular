using AutoMapper;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Controllers
{

    public class BugController : BaseController
    {
        public BugController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
        [HttpGet("not-found")]
        public async Task<IActionResult> GetNotFound()
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(1000);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        [HttpGet("server-error")]
        public async Task<IActionResult> GetServerError()
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(1000);
            category.Name= "";
            return Ok(category);
        }
        [HttpGet("bad-request/{id}")]
        public async Task<IActionResult> GetBadRequest(int id)
        {
            return Ok();
        }
        [HttpGet("bad-request/")]
        public async Task<IActionResult> GetBadRequest()
        {
            return BadRequest();
        }


    }
}
