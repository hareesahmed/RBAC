using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.IRepository.EnquiryTypes
{
    public interface IEnquiryTypeRepository
    {
        Task<IEnumerable<EnquiryType>> GetAllAsync();
        Task<EnquiryType> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(EnquiryType menuItem);
        Task<bool> UpdateAsync(EnquiryType menuItem);
        Task<bool> DeleteAsync(Guid id);
    }
}
