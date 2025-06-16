using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.IRepository.SalesType
{
    public interface ISalesTypeRepository
    {
        Task<IEnumerable<SalesTypes>> GetAllAsync();
        Task<SalesTypes> GetByIdAsync(int id);
        Task<int> CreateAsync(SalesTypes businessType);
        Task<bool> UpdateAsync(SalesTypes salesType);
        Task<bool> DeleteAsync(int id);
    }
}
