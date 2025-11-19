using RS2Seminar.Application.Models.SearchObjects;
using RS2Seminar.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RS2Seminar.Application.Contracts.Service
{
    public interface ICRUDService<T, TSearch, TInsert, TUpdate> : IService<T,TSearch> where T : class where TSearch
        : BaseSearchObject where TInsert : class where TUpdate : class
    {
        Task<T> CreateAsync(TInsert request);
        Task<T?> UpdateAsync(int id, TUpdate request);
        Task<bool> DeleteAsync(int id);
    }
}
