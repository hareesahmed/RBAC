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
        Task<List<Resource>> GetAllResourcesAsync();
        Task<Resource?> GetResourceByExtIdAsync(Guid extId);
        Task<Guid> CreateResourcesAsync(Resource resource);
        Task<bool> UpdateResourcesByExtIdAsync(Resource resource);
        Task<bool> DeleteResourcesByExtIdAsync(Guid extId);
    }
}

