using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.Countries
{
    public class CountryRepository : ICountryRepository
    {
        private readonly DapperContext _dapperContext;
        public CountryRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Country>> GetAllCountryAsync()
        {
            var getAllCountryQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    country_id AS CountryId,
                    dialing_code AS DialingCode,
                    currency_code AS CurrencyCode,
                    is_active AS IsActive,
                    timezone_region AS TimezoneRegion,
                    locale_code AS LocaleCode,
                    screen_id AS ScreenId,
                    is_deleted AS IsDeleted,
                    ""CreatedBy"",
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM core_schema.country
                WHERE is_deleted = false;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<Country>(getAllCountryQuery);
        }

        public async Task<Country> GetCountryByExtIdAsync(Guid extId)
        {
            var getCountryByExtIdQuery = @"
        SELECT 
            id AS Id,
            ext_id AS ExtId,
            country_id AS CountryId,
            dialing_code AS DialingCode,
            currency_code AS CurrencyCode,
            is_active AS IsActive,
            timezone_region AS TimezoneRegion,
            locale_code AS LocaleCode,
            screen_id AS ScreenId,
            is_deleted AS IsDeleted,
            ""CreatedBy"",
            created_at AS CreatedAt,
            updated_by AS UpdatedBy, 
            updated_at AS UpdatedAt
        FROM core_schema.country
        WHERE ext_id = @ExtId AND is_deleted = false;
    ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Country>(getCountryByExtIdQuery, extId);
        }

        public async Task<Guid> CreateCountryAsync(Country country)
        {
            var createCountryQuery = @"
        INSERT INTO core_schema.country
        (ext_id, country_id, dialing_code, currency_code, is_active, timezone_region, locale_code, screen_id,
         is_deleted, ""CreatedBy"", created_at, updated_by, updated_at)
        VALUES
        (@ExtId, @CountryId, @DialingCode, @CurrencyCode, @IsActive, @TimezoneRegion, @LocaleCode, @ScreenId,
         @IsDeleted, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
        RETURNING ext_id;
    ";

            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(createCountryQuery, country);
        }

        public async Task<bool> UpdateCountryByExtIdAsync(Country country)
        {
            var updateCountryQuery = @"
        UPDATE core_schema.country SET
            country_id = @CountryId,
            dialing_code = @DialingCode,
            currency_code = @CurrencyCode,
            is_active = @IsActive,
            timezone_region = @TimezoneRegion,
            locale_code = @LocaleCode,
            screen_id = @ScreenId,
            updated_by = @UpdatedBy,
            updated_at = @UpdatedAt
        WHERE ext_id = @ExtId AND is_deleted = false;
    ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(updateCountryQuery, country);
        }

        public async Task<bool> DeleteCountryByExtIdAsync(Guid extId)
        {
            var deleteCountryQuery = @"
        UPDATE core_schema.country
        SET is_deleted = true,
            is_active = false,
            updated_at = @UpdatedAt
        WHERE ext_id = @ExtId;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(deleteCountryQuery, extId);
        }
    }
}
