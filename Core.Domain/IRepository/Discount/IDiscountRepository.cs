using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.Discount
{
    public interface IDiscountRepository
    {
        Task<int> CreateDiscountAsync(Discounts discount);
        Task<Discounts> GetDiscountByExtIdAsync(Guid extId);
        Task<IEnumerable<Discounts>> GetAllDiscountsAsync();
        Task<bool> UpdateDiscountByExtIdAsync(Discounts discount);
        Task<bool> DeleteDiscountByExtIdAsync(Guid extId);
    }
}
