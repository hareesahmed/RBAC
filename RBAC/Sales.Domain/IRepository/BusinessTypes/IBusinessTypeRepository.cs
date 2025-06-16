using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.IRepository.BusinessTypes
{
    public interface IBusinessTypeRepository
    {
        Task<IEnumerable<BusinessType>> GetAllAsync();
        Task<BusinessType> GetByIdAsync(int id);
        Task<int> CreateAsync(BusinessType businessType);
        Task<bool> UpdateAsync(BusinessType businessType);
        Task<bool> DeleteAsync(int id);
    }
}
