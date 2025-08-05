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

namespace UserManagement.Infrastructure.Repository.Users
{
    public class UsersRepository : IUsersRepository
    {
        private readonly DapperContext _dbConnectionFactory;
        private readonly DapperContext2 _dbConnectionFactory2;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersRepository(DapperContext dbConnectionFactory, IHttpContextAccessor httpContextAccessor,DapperContext2 dbConnectionFactory2)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _httpContextAccessor = httpContextAccessor;
            _dbConnectionFactory2 = dbConnectionFactory2;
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
            RETURNING ext_id;";

            var parameters = new
            {
                user.OrganizationId,
                user.Username,
                user.Email,
                user.PasswordHash,
                user.FirstName,
                user.LastName,
                user.Phone,
                user.AvatarUrl,
                user.IsActive,
                user.IsVerified,
                Preferences = JsonSerializer.Serialize(user.Preferences),
                user.CreatedBy,
                user.UpdatedBy
            };

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var newId = await connection.ExecuteScalarAsync<Guid>(sql, parameters);
            user.ExtId = newId;
            return newId;
        }

        public async Task<int> DeleteUsersAsync(Guid ExtId)
        {
            const string sql = @"
                UPDATE manage_users.users 
                SET 
                    is_deleted = true
                WHERE ext_id = @ExtId;
            ";
           
           // const string sql = "DELETE FROM manage_users.users WHERE ext_id = @ExtId;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var affectedRows=await connection.ExecuteAsync(sql, new {ExtId = ExtId, DeletedAt = DateTimeOffset.UtcNow });
            return affectedRows;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            const string sql = "SELECT * FROM manage_users.users;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryAsync<User>(sql);
        }

        public async Task<User> GetByIdUsersAsync(Guid ExtId)
        {
            const string sql = "SELECT * FROM manage_users.users WHERE ext_id = @ExtId;";
            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { ExtId = ExtId });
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
                IsVerified = @IsVerified,
                UpdatedAt = CURRENT_TIMESTAMP,
                UpdatedBy = @UpdatedBy,
                preferences = @Preferences::jsonb
            WHERE ext_id = @ExtId;";

            var parameters = new
            {
                user.Username,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Phone,
                user.AvatarUrl,
                user.IsActive,
                user.IsVerified,
                user.UpdatedBy,
                Preferences = JsonSerializer.Serialize(user.Preferences),
                user.Id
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
            const string sql = "SELECT manage_users.get_user_login_details2(@UserId)";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();

            var json = await connection.ExecuteScalarAsync<string>(sql, new { UserId = userId });

            return Newtonsoft.Json.JsonConvert.DeserializeObject<LoginDTO>(json);
        }
    }
}
