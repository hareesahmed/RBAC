using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Users
{
    public interface IUsersRep
    {
        Task<Guid> CreateUsersAsync(User user);
        Task UpdateUsersAsync(User user);
        Task<User> GetByIdUsersAsync(Guid id);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task DeleteUsersAsync(Guid id);
    }
}
