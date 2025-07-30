using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.Contact
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contacts>> GetAllAsync();
        Task<Contacts> GetByIdAsync(Guid extId);
        Task<Guid> CreateAsync(Contacts businessType);
        Task<bool> UpdateAsync(Contacts businessType);
        Task<bool> DeleteAsync(Guid extId);
    }
}
