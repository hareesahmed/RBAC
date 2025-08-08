using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Organizations
{
    public interface IOrganizationRepository
    {
        Task<IEnumerable<Organization>> GetAllOrganizationAsync();
        Task<Organization?> GetOrganizationByExtIdAsync(Guid ExtId);
        Task<Guid> CreateOrganizationAsync(Organization organization);
        Task<bool> UpdateOrganizationByExtIdAsync(Organization organization);
        Task<bool> DeleteOrganizationByExtIdAsync(Guid ExtId);

    }
}
