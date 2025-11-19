using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RS2Seminar.Application.Contracts.Service;
using RS2Seminar.Application.Models.DTO;
using RS2Seminar.Application.Models.Requests;
using RS2Seminar.Application.Models.SearchObjects;

namespace RS2Seminar.Presentation.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : BaseCRUDController<ProductResponse, ProductSearchObject , ProductInsertRequest, ProductUpdateRequest>
    {
        public ProductController(IProductService service) : base(service)
        {
            
        }
    }
}
