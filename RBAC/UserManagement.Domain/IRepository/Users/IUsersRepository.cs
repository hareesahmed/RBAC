using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Domain.IRepository.Users
{
    public interface IUsersRepository
    {
        Task<Guid> CreateUsersAsync(User user);
        Task UpdateUsersAsync(User user);
        Task<User> GetByIdUsersAsync(Guid ExtId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<int> DeleteUsersAsync(Guid ExtId);
        Task<LoginDTO> GetLoginDetailsByUserIdAsync(Guid userId);
    }
}
