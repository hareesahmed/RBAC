using Dapper;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Responses;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Users
{
    public class UsersRepository : IUsersRepository
    {
        private readonly DapperContext _dapperContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersRepository(DapperContext dapperContext, IHttpContextAccessor httpContextAccessor)
        {
            _dapperContext = dapperContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var getAllUserQuery = UsersQueries.GetAll;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            return await connection.QueryAsync<User>(getAllUserQuery);
        }

        public async Task<User> GetUsersByExtIdAsync(Guid extId)
        {
             var getByIdUserQuery = UsersQueries.GetByExtId;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            return await connection.QueryFirstOrDefaultAsync<User>(getByIdUserQuery, new { ExtId = extId });
        }
        public async Task<Guid> CreateUsersAsync(User user)
        {
            var createUserQuery = UsersQueries.Post;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(createUserQuery, user);
            return result > 0 ? user.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateUsersAsync(User user)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var updateUserQuery = UsersQueries.Put;

            var result = await connection.ExecuteAsync(updateUserQuery, user);
            return result > 0;
        }

        public async Task<bool> DeleteUsersByExtIdAsync(Guid extId)
        {
            var deleteUserQuery = UsersQueries.Delete;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(deleteUserQuery, new { ExtId = extId });
            return result > 0;
        }

        public async Task<LoginDTO> GetLoginDetailsByUserExtIdAsync(Guid extId)
        {
            var getLoginDetailQuery = UsersQueries.GetLoginDetails;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(getLoginDetailQuery, new { ExtId = extId });

            return JsonConvert.DeserializeObject<LoginDTO>(json);
        }
    }
}
