using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RS2Seminar.Application.Contracts.Service;
using RS2Seminar.Application.Models.DTO;
using RS2Seminar.Application.Models.SearchObjects;
using RS2Seminar.Domain.Helpers;

namespace RS2Seminar.Presentation.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BaseController <T,TSearch> : ControllerBase
        where T : class
        where TSearch : BaseSearchObject, new()
    {
        protected readonly IService<T, TSearch> _service;
        public BaseController(IService<T, TSearch> service)
        {
            _service = service;
        }
        [HttpGet("")]
        public async Task<PagedResult<T>> Get([FromQuery] TSearch? search = null)
        {
            return await _service.GetAsync(search ?? new TSearch());
        }

        [HttpGet("{id}")]
        public async Task<T?> GetById(int id)
        {
            return await _service.GetByIdAsync(id);
        }
    }
}
