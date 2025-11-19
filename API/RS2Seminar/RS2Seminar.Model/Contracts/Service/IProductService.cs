using RS2Seminar.Application.Models.DTO;
using RS2Seminar.Application.Models.Requests;
using RS2Seminar.Application.Models.SearchObjects;


namespace RS2Seminar.Application.Contracts.Service
{
    public interface IProductService : ICRUDService<ProductResponse, ProductSearchObject, ProductInsertRequest, ProductUpdateRequest>
    {
    }
}
