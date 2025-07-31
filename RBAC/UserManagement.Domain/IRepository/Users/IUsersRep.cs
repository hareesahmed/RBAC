using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Domain.IRepository.Users
{
    public interface IUsersRep
    {
        Task<Guid> CreateUsersAsync(User user);
        Task UpdateUsersAsync(User user);
        Task<User> GetByIdUsersAsync(Guid id);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task DeleteUsersAsync(Guid id);
        Task<LoginDTO> GetLoginDetailsByUserIdAsync(Guid userId);
        Task<LoginDTO2> GetLoginDetailsByUserIdAsync2(Guid userId);
    }
}
