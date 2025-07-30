using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.PriceType
{
    public interface IPriceTypeRepository
    {
        Task<int> CreatePriceTypeAsync(PriceTypes priceType);
        Task<PriceTypes> GetPriceTypeByIdAsync(Guid extId);
        Task<IEnumerable<PriceTypes>> GetAllPriceTypesAsync();
        Task<bool> UpdatePriceTypeAsync(PriceTypes priceType);
        Task<bool> DeletePriceTypeAsync(Guid extId);
    }
}
