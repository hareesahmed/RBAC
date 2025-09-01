using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Microservices
{
    public interface IMicroserviceRepository
    {
        Task CreateMicroserviceAsync(Microservice microservice);
        Task<List<Microservice>> GetAllMicroserviceAsync();
        Task<Microservice?> GetMicroserviceByExtIdAsync(Guid ExtId);
        Task<bool> UpdateMicroserviceByExtIdAsync(Microservice microservice);
        Task<bool> DeleteMicroserviceAsync(Guid ExtId);
    }

}
