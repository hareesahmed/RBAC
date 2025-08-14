using Dapper;
using Microsoft.AspNetCore.Http;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Responses;
using UserManagement.Infrastructure.DbConnection;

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
            const string getAllUserQuery = "SELECT id as Id,ext_id as ExtId, organization_id as OrganizationId,username as Username,email as Email,password_hash as PasswordHash,first_name as FirstName,last_name as LastName, phone as Phone,avatar_url as AvatarUrl,is_active as IsActive,is_verified as IsVerified,preferences as Preferences,created_at as CreatedAt,created_by as CreatedBy ,updated_at as UpdatedAt,updated_by as UpdatedBy FROM manage_users.users;";
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            return await connection.QueryAsync<User>(getAllUserQuery);
        }

        public async Task<User> GetUsersByExtIdAsync(Guid extId)
        {
            const string getByIdUserQuery = "SELECT organization_id as OrganizationId,username as Username,email as Email,password_hash as PasswordHash,first_name as FirstName,last_name as LastName, phone as Phone,avatar_url as AvatarUrl,is_active as IsActive,is_verified as IsVerified,preferences as Preferences,created_at as CreatedAt,created_by as CreatedBy ,updated_at as UpdatedAt,updated_by as UpdatedBy FROM manage_users.users WHERE ext_id = @ExtId;";
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<User>(getByIdUserQuery, new { ExtId = extId });
        }
        public async Task<Guid> CreateUsersAsync(User user)
        {
            const string createUserQuery = @"
                    INSERT INTO manage_users.users (
                        organization_id, username, email, password_hash,
                        first_name, last_name, phone, avatar_url, is_active,
                        is_verified, preferences, created_by, updated_by
                    )
                    VALUES (
                        @OrganizationId, @Username, @Email, @PasswordHash,
                        @FirstName, @LastName, @Phone, @AvatarUrl, @IsActive,
                        @IsVerified, @Preferences::jsonb, @CreatedBy, @UpdatedBy
                    )
                    RETURNING ext_id;";


            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var result = await connection.ExecuteAsync(createUserQuery, user);
            return result > 0 ? user.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateUsersAsync(User user)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            const string updateUserQuery = @"
                  UPDATE manage_users.users
                  SET
                      username = @Username,
                      email = @Email,
                      first_name = @FirstName,
                      last_name = @LastName,
                      phone = @Phone,
                      avatar_url = @AvatarUrl,
                      is_active = @IsActive,
                      is_verified = @IsVerified,
                      updated_at = CURRENT_TIMESTAMP,
                      updated_by = @UpdatedBy,
                      preferences = @Preferences::jsonb
                  WHERE ext_id = @ExtId;";

            var result = await connection.ExecuteAsync(updateUserQuery, user);
            return result > 0;
        }

        public async Task<bool> DeleteUsersByExtIdAsync(Guid extId)
        {
            var deleteUserQuery = @"
                    UPDATE manage_users.users 
                    SET is_deleted = true,
                        updated_at = CURRENT_TIMESTAMP
                    WHERE ext_id = @ExtId;";

            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var result = await connection.ExecuteAsync(deleteUserQuery, new { ExtId = extId });
            return result > 0;
        }

        public async Task<LoginDTO> GetLoginDetailsByUserExtIdAsync(Guid extId)
        {
            const string getLoginDetailQuery = "SELECT manage_users.get_user_login_details(@ExtId)";

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(getLoginDetailQuery, new { ExtId = extId });

            return Newtonsoft.Json.JsonConvert.DeserializeObject<LoginDTO>(json);
        }
    }
}
