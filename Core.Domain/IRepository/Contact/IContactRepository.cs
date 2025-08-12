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
        Task<IEnumerable<Contacts>> GetAllContactAsync();
        Task<Contacts> GetContactByExtIdAsync(Guid extId);
        Task<Guid> CreateContactAsync(Contacts businessType);
        Task<bool> UpdateContactByExtIdAsync(Contacts businessType);
        Task<bool> DeleteContactByExtIdAsync(Guid extId);
    }
}
