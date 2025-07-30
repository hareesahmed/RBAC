using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Countries
{
    public class CountryRepository : ICountryRepository
    {
        private readonly IDbConnection _db;

        public CountryRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Country>> GetAllAsync()
        {
            var sql = @"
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

            return await _db.QueryAsync<Country>(sql);
        }

        public async Task<Country> GetByExtIdAsync(Guid extId)
        {
            var sql = @"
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

            return await _db.QueryFirstOrDefaultAsync<Country>(sql, new { ExtId = extId });
        }

        public async Task<Guid> CreateAsync(Country country)
        {
            if (country.ExtId == Guid.Empty)
                country.ExtId = Guid.NewGuid();

            var sql = @"
        INSERT INTO core_schema.country
        (ext_id, country_id, dialing_code, currency_code, is_active, timezone_region, locale_code, screen_id,
         is_deleted, ""CreatedBy"", created_at, updated_by, updated_at)
        VALUES
        (@ExtId, @CountryId, @DialingCode, @CurrencyCode, @IsActive, @TimezoneRegion, @LocaleCode, @ScreenId,
         @IsDeleted, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
        RETURNING ext_id;
    ";

            return await _db.ExecuteScalarAsync<Guid>(sql, country);
        }

        public async Task<bool> UpdateAsync(Country country)
        {
            var sql = @"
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

            var rows = await _db.ExecuteAsync(sql, country);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
        UPDATE core_schema.country
        SET is_deleted = true,
            is_active = false,
            updated_at = @UpdatedAt
        WHERE ext_id = @ExtId;
    ";

            var rows = await _db.ExecuteAsync(sql, new { ExtId = extId, UpdatedAt = DateTime.UtcNow });
            return rows > 0;
        }
    }
}
