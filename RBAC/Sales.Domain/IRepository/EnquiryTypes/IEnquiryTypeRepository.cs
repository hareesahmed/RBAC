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
        Task<EnquiryType> GetByIdAsync(int id);
        Task<int> CreateAsync(EnquiryType enquiryType);
        Task<bool> UpdateAsync(EnquiryType enquiryType);
        Task<bool> DeleteAsync(int id);
    }
}
