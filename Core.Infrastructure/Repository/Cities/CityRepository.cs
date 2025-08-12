using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Cities
{
    public class CityRepository : ICityRepository
    {
        private readonly DapperContext _context;

        public CityRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<City>> GetAllAsync()
        {
            var sql = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    customer_id AS CustomerId,
                    ""Country_id"" AS CountryId,
                    ""City_id"" AS CityId,
                    ""Additional City 1"" AS AdditionalCity1,
                    ""Additional City 2"" AS AdditionalCity2,
                    is_active AS IsActive,
                    is_deleted AS IsDeleted,
                    screen_id AS ScreenId,
                    ""CreatedBy"" AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM core_schema.city
                WHERE is_active = true AND is_deleted = false;
            ";

            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<City>(sql);
        }

        public async Task<City> GetByIdAsync(Guid extId)
        {
            var sql = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    customer_id AS CustomerId,
                    ""Country_id"" AS CountryId,
                    ""City_id"" AS CityId,
                    ""Additional City 1"" AS AdditionalCity1,
                    ""Additional City 2"" AS AdditionalCity2,
                    is_active AS IsActive,
                    is_deleted AS IsDeleted,
                    screen_id AS ScreenId,
                    ""CreatedBy"" AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM core_schema.city
                WHERE ext_id = @ExtId AND is_active = true AND is_deleted = false;
            ";

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<City>(sql, extId);
        }

        public async Task<Guid> CreateAsync(City city)
        {
            var sql = @"
                INSERT INTO core_schema.city 
                (ext_id, customer_id, ""Country_id"", ""City_id"", ""Additional City 1"", ""Additional City 2"",
                 is_active, is_deleted, screen_id, ""CreatedBy"", created_at, updated_by, updated_at)
                VALUES 
                (@ExtId, @CustomerId, @CountryId, @CityId, @AdditionalCity1, @AdditionalCity2,
                 @IsActive, @IsDeleted, @ScreenId, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
                RETURNING ext_id;
            ";

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(sql, city);
        }

        public async Task<bool> UpdateAsync(City city)
        {
            var sql = @"
                UPDATE core_schema.city SET
                    customer_id = @CustomerId,
                    ""Country_id"" = @CountryId,
                    ""City_id"" = @CityId,
                    ""Additional City 1"" = @AdditionalCity1,
                    ""Additional City 2"" = @AdditionalCity2,
                    is_active = @IsActive,
                    is_deleted = @IsDeleted,
                    screen_id = @ScreenId,
                    updated_by = @UpdatedBy,
                    updated_at = @UpdatedAt
                WHERE ext_id = @ExtId;
            ";
            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(sql, city);
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
                UPDATE core_schema.city SET
                    is_active = false,
                    is_deleted = true
                WHERE ext_id = @ExtId;
            ";

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(sql, extId);
        }
    }
}
