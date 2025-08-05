using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Text.Json;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Responses;
using UserManagement.Infrastructure.DbConnection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace UserManagement.Infrastructure.Repository.Users
{
    public class UsersRepository : IUsersRepository
    {
        private readonly DapperContext _dbConnectionFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersRepository(DapperContext dbConnectionFactory, IHttpContextAccessor httpContextAccessor)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            const string sql = "SELECT organization_id as OrganizationId,username as Username,email as Email,password_hash as PasswordHash,first_name as FirstName,last_name as LastName, phone as Phone,avatar_url as AvatarUrl,is_active as IsActive,is_verified as IsVerified,preferences as Preferences,created_at as CreatedAt,created_by as CreatedBy ,updated_at as UpdatedAt,updated_by as UpdatedBy FROM manage_users.users;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryAsync<User>(sql);
        }

        public async Task<User> GetByIdUsersAsync(Guid ExtId)
        {
            const string sql = "SELECT organization_id as OrganizationId,username as Username,email as Email,password_hash as PasswordHash,first_name as FirstName,last_name as LastName, phone as Phone,avatar_url as AvatarUrl,is_active as IsActive,is_verified as IsVerified,preferences as Preferences,created_at as CreatedAt,created_by as CreatedBy ,updated_at as UpdatedAt,updated_by as UpdatedBy FROM manage_users.users WHERE ext_id = @ExtId;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { ExtId = ExtId });
        }
        public async Task<Guid> CreateUsersAsync(User user)
        {
            const string query = @"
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

           
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            user.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, user);
            return result > 0 ? user.ExtId : Guid.Empty;


        }
        public async Task<bool> DeleteUsersAsync(Guid extId)
        {
            var query = @"
        UPDATE manage_users.users 
        SET is_deleted = true,
            updated_at = CURRENT_TIMESTAMP
        WHERE ext_id = @ExtId;";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var affectedRows =await connection.ExecuteAsync(query, new { ExtId = extId });
            return affectedRows > 0;
        }

   

        public async Task<bool> UpdateUsersAsync(User user)
        {
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();

            const string query = @"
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

            var result = await connection.ExecuteAsync(query, user);
            return result > 0;

        }

        //public async Task<Guid> CreateAsync(User user)
        //{
        //    using var connection = new NpgsqlConnection(_connectionstring);
        //    var parameters = new
        //    {
        //        p_username = user.Username,
        //        p_lastname = user.LastName
        //    };

        //    //var newId = await connection.ExecuteScalarAsync<Guid>(
        //    //    "SELECT insert_order(@p_order_date::date, @p_total_amount);", parameters);

        //    const string sql = "INSERT INTO Users (Username, LastName) VALUES (@p_username, @p_lastname) RETURNING Id;";
        //    var newId = await connection.ExecuteScalarAsync<Guid>(sql, parameters);
        //    user.Id = newId;
        //    return user.Id;
        //}

        //public async Task<Guid> CreateAsync(User user)
        //{
        //    using var connection = new NpgsqlConnection(_connectionstring);
        //    const string sql = @"
        //    INSERT INTO manage_users.users (
        //        organization_id, username, email, password_hash,
        //        first_name, last_name, phone, avatar_url, is_active,
        //        is_verified, preferences, created_by, updated_by
        //    )
        //    VALUES (
        //        @OrganizationId, @Username, @Email, @PasswordHash,
        //        @FirstName, @LastName, @Phone, @AvatarUrl, @IsActive,
        //        @IsVerified, @Preferences::jsonb, @CreatedBy, @UpdatedBy
        //    )
        //    RETURNING id;";

        //    var newId = await connection.ExecuteScalarAsync<Guid>(sql, user);
        //    user.Id = newId;
        //    return user.Id;
        //}

        public async Task<LoginDTO> GetLoginDetailsByUserIdAsync(Guid userId)
        {
            const string sql = "SELECT manage_users.get_user_login_details2(@UserId)";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(sql, new { UserId = userId });

            return Newtonsoft.Json.JsonConvert.DeserializeObject<LoginDTO>(json);
        }
    }
}
