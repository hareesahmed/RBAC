using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Resources
{
    public interface IResourcesRepository
    {
        Task<IEnumerable<Resource>> GetAllResourcesAsync();
        Task<Resource?> GetByIdResourcesAsync(Guid ExtId);
        Task<Guid> CreateResourcesAsync(Resource resource);
        Task<bool> UpdateResourcesAsync(Resource resource);
        Task<bool> DeleteResourcesAsync(Guid ExtId);

    }
}
