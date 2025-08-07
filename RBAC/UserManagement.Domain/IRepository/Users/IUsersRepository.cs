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
        Task<bool> UpdateUsersAsync(User user);
        Task<User> GetUsersByExtIdAsync(Guid ExtId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> DeleteUsersByExtIdAsync(Guid ExtId);
        Task<LoginDTO> GetLoginDetailsByUserExtIdAsync(Guid userId);
    }
}
