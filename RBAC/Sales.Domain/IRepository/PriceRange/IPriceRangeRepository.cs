using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.IRepository.PriceRange
{
    public interface IPriceRangeRepository
    {
        Task<IEnumerable<PriceRanges>> GetAllAsync();
        Task<PriceRanges> GetByIdAsync(int id);
        Task<int> CreateAsync(PriceRanges businessType);
        Task<bool> UpdateAsync(PriceRanges priceRange);
        Task<bool> DeleteAsync(int id);
    }
}
