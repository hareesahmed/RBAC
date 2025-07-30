using Core.Domain.Models.Entity;
using Dapper;
using IRepository.Currencies;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Currencies
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly IDbConnection _db;

        public CurrencyRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Currency>> GetAllAsync()
        {
            var sql = @"
                SELECT id,ext_id as ExtId,
                    currency_code as CurrencyCode,
                    currency_name as CurrencyName,
                    currency_symbol as CurrencySymbol,
                    is_active as IsActive,
                    exchange_rate_to_base as ExchangeRateToBase,
                    screen_id as ScreenId 
                FROM core_schema.currency 
                WHERE is_deleted = false;
            ";
            return await _db.QueryAsync<Currency>(sql);
        }

        public async Task<Currency?> GetByExtIdAsync(Guid extId)
        {
            var sql = @"
                SELECT id,ext_id as ExtId,
                    currency_code as CurrencyCode,
                    currency_name as CurrencyName,
                    currency_symbol as CurrencySymbol,
                    is_active as IsActive,
                    exchange_rate_to_base as ExchangeRateToBase,
                    screen_id as ScreenId 
                FROM core_schema.currency 
                WHERE ext_id = @ExtId AND is_deleted = false;
            ";
            return await _db.QueryFirstOrDefaultAsync<Currency>(sql, new { ExtId = extId });
        }

        public async Task<Guid> CreateAsync(Currency currency)
        {
            var sql = @"
                INSERT INTO core_schema.currency (
                    ext_id,
                    currency_code,
                    currency_name,
                    currency_symbol,
                    is_active,
                    exchange_rate_to_base,
                    screen_id,
                    is_deleted,
                    ""CreatedBy"",
                    created_at,
                    updated_by,
                    updated_at
                ) VALUES (
                    @ExtId,
                    @CurrencyCode,
                    @CurrencyName,
                    @CurrencySymbol,
                    @IsActive,
                    @ExchangeRateToBase,
                    @ScreenId,
                    @IsDeleted,
                    @CreatedBy,
                    @CreatedAt,
                    @UpdatedBy,
                    @UpdatedAt
                ) RETURNING ext_id;
            ";

            currency.ExtId = Guid.NewGuid();
            currency.CreatedAt = currency.UpdatedAt = DateTime.UtcNow;

            return await _db.ExecuteScalarAsync<Guid>(sql, currency);
        }

        public async Task<bool> UpdateAsync(Currency currency)
        {
            var sql = @"
                UPDATE core_schema.currency SET
                    currency_code = @CurrencyCode,
                    currency_name = @CurrencyName,
                    currency_symbol = @CurrencySymbol,
                    is_active = @IsActive,
                    exchange_rate_to_base = @ExchangeRateToBase,
                    screen_id = @ScreenId,
                    is_deleted = @IsDeleted,
                    updated_by = @UpdatedBy,
                    updated_at = @UpdatedAt
                WHERE ext_id = @ExtId;
            ";

            currency.UpdatedAt = DateTime.UtcNow;

            var rows = await _db.ExecuteAsync(sql, currency);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
                UPDATE core_schema.currency 
                SET is_deleted = true,is_active=false, updated_at = @UpdatedAt 
                WHERE ext_id = @ExtId;
            ";
            var rows = await _db.ExecuteAsync(sql, new
            {
                ExtId = extId,
                UpdatedAt = DateTime.UtcNow
            });
            return rows > 0;
        }
    }
}
