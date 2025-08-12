using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.Cities
{
    public class CityRepository : ICityRepository
    {
        private readonly DapperContext _dapperContext;
        public CityRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<City>> GetAllCityAsync()
        {
            var getAllCityQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<City>(getAllCityQuery);
        }

        public async Task<City> GetCityByExtIdAsync(Guid extId)
        {
            var getCityByExtIdQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<City>(getCityByExtIdQuery, extId);
        }

        public async Task<Guid> CreateCityAsync(City city)
        {
            var createCityQuery = @"
                INSERT INTO core_schema.city 
                (ext_id, customer_id, ""Country_id"", ""City_id"", ""Additional City 1"", ""Additional City 2"",
                 is_active, is_deleted, screen_id, ""CreatedBy"", created_at, updated_by, updated_at)
                VALUES 
                (@ExtId, @CustomerId, @CountryId, @CityId, @AdditionalCity1, @AdditionalCity2,
                 @IsActive, @IsDeleted, @ScreenId, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
                RETURNING ext_id;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(createCityQuery, city);
        }

        public async Task<bool> UpdateCityByExtIdAsync(City city)
        {
            var updateCityQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(updateCityQuery, city);
        }

        public async Task<bool> DeleteCityByExtIdAsync(Guid extId)
        {
            var deleteCityQuery = @"
                UPDATE core_schema.city SET
                    is_active = false,
                    is_deleted = true
                WHERE ext_id = @ExtId;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(deleteCityQuery, extId);
        }
    }
}
