using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;
using IRepository.Currencies;

namespace Core.Infrastructure.Repository.Currencies
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly DapperContext _dapperContext;
        public CurrencyRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Currency>> GetAllCurrencyAsync()
        {
            var getAllCurrencyQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<Currency>(getAllCurrencyQuery);
        }

        public async Task<Currency?> GetCurrencyByExtIdAsync(Guid extId)
        {
            var getCurrencyByExtIdQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Currency>(getCurrencyByExtIdQuery, extId);
        }

        public async Task<Guid> CreateCurrencyAsync(Currency currency)
        {
            var createCurrencyQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(createCurrencyQuery, currency);
        }

        public async Task<bool> UpdateCurrencyByExtIdAsync(Currency currency)
        {
            var updateCurrencyQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(updateCurrencyQuery, currency);
        }

        public async Task<bool> DeleteCurrencyAsync(Guid extId)
        {
            var deleteCurrencyQuery = @"
                UPDATE core_schema.currency 
                SET is_deleted = true,is_active=false, updated_at = CURRENT_TIMESTAMP 
                WHERE ext_id = @ExtId;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(deleteCurrencyQuery, extId);
        }
    }
}
