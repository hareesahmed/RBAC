using MediatR;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Npgsql;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using System.Text.Json;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Infrastructure.Repository.Users
{
    public class UsersRep : IUsersRep
    {
        private readonly DapperContext _dbConnectionFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersRep(DapperContext dbConnectionFactory, IHttpContextAccessor httpContextAccessor)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Guid> CreateUsersAsync(User user)
        {
            const string sql = @"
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
            RETURNING id;";

            var parameters = new
            {
                user.organization_id,
                user.Username,
                user.Email,
                user.password_hash,
                user.FirstName,
                user.LastName,
                user.Phone,
                user.AvatarUrl,
                user.IsActive,
                user.is_verified,
                Preferences = System.Text.Json.JsonSerializer.Serialize(user.Preferences),
                user.CreatedBy,
                user.UpdatedBy
            };

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var newId = await connection.ExecuteScalarAsync<Guid>(sql, parameters);
            user.id = newId;
            return newId;
        }

        public async Task DeleteUsersAsync(Guid id)
        {
            const string sql = @"
                UPDATE manage_users.users 
                SET 
                    is_deleted = true,
                    deleted_at = @DeletedAt
                WHERE id = @Id;
            ";
           
           // const string sql = "DELETE FROM manage_users.users WHERE id = @Id;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            await connection.ExecuteAsync(sql, new { Id = id, DeletedAt = DateTimeOffset.UtcNow });
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            const string sql = "SELECT * FROM manage_users.users;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryAsync<User>(sql);
        }

        public async Task<User> GetByIdUsersAsync(Guid id)
        {
            const string sql = "SELECT id,username,email,first_name as FirstName,last_name as LastName,organization_id FROM manage_users.users WHERE id = @Id;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task UpdateUsersAsync(User user)
        {
            const string sql = @"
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
            WHERE id = @Id;";

            var parameters = new
            {
                user.Username,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Phone,
                user.AvatarUrl,
                user.IsActive,
                user.is_verified,
                user.UpdatedBy,
                Preferences = JsonSerializer.Serialize(user.Preferences),
                user.id
            };

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            await connection.ExecuteAsync(sql, parameters);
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
            const string sql = "SELECT manage_users.get_user_login_details(@UserId)";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(sql, new { UserId = userId });

            return Newtonsoft.Json.JsonConvert.DeserializeObject<LoginDTO>(json);
        }
        public async Task<LoginDTO2> GetLoginDetailsByUserIdAsync2(Guid userId)
        {
            const string sql = "SELECT manage_users.get_user_login_details2(@UserId)";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(sql, new { UserId = userId });

            return Newtonsoft.Json.JsonConvert.DeserializeObject<LoginDTO2>(json);
        }
    }
}
