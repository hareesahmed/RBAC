using Dapper;
using Sales.Domain.IRepository.PriceRange;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Infrastructure.Repository.PriceRange
{
    public class PriceRangeRepository : IPriceRangeRepository
    {
        private readonly IDbConnection _db;
        public PriceRangeRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<PriceRanges>> GetAllAsync()
        {
            var sql = @"
        SELECT 
            price_range_id AS PriceRangeId,
            company_id AS CompanyId,
            price_range_value AS PriceRangeValue,
            currency_id AS CurrencyId,
            valid_from AS ValidFrom,
            is_active AS IsActive,
            login_id AS LoginId,
            creation_date AS CreationDate,
            host_name AS HostName,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
        FROM sales_schema.price_ranges
        WHERE is_active = true;
    ";

            return await _db.QueryAsync<PriceRanges>(sql);
        }

        public async Task<PriceRanges> GetByIdAsync(int id)
        {
            var sql = @"
        SELECT 
            price_range_id AS PriceRangeId,
            company_id AS CompanyId,
            price_range_value AS PriceRangeValue,
            currency_id AS CurrencyId,
            valid_from AS ValidFrom,
            is_active AS IsActive,
            login_id AS LoginId,
            creation_date AS CreationDate,
            host_name AS HostName,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
        FROM sales_schema.price_ranges
        WHERE price_range_id = @Id AND is_active = true;
    ";

            return await _db.QueryFirstOrDefaultAsync<PriceRanges>(sql, new { Id = id });
        }
        public async Task<int> CreateAsync(PriceRanges priceRange)
        {
            var sql = @"
        INSERT INTO sales_schema.price_ranges (
            company_id,
            price_range_value,
            currency_id,
            valid_from,
            is_active,
            login_id,
            creation_date,
            host_name,
            updated_by,
            updated_at
        )
        VALUES (
            @CompanyId,
            @PriceRangeValue,
            @CurrencyId,
            @ValidFrom,
            @IsActive,
            @LoginId,
            @CreationDate,
            @HostName,
            @UpdatedBy,
            @UpdatedAt
        )
        RETURNING price_range_id;
    ";

            var now = DateTimeOffset.UtcNow;
            priceRange.CreationDate = now;
            priceRange.UpdatedAt = now;
            priceRange.ValidFrom = now;

            return await _db.ExecuteScalarAsync<int>(sql, priceRange);
        }
        public async Task<bool> UpdateAsync(PriceRanges priceRange)
        {
            var sql = @"
        UPDATE sales_schema.price_ranges SET
            company_id = @CompanyId,
            price_range_value = @PriceRangeValue,
            currency_id = @CurrencyId,
            valid_from = @ValidFrom,
            is_active = @IsActive,
            login_id = @LoginId,
            host_name = @HostName,
            updated_by = @UpdatedBy,
            updated_at = @UpdatedAt
        WHERE price_range_id = @PriceRangeId;
    ";

            priceRange.UpdatedAt = DateTimeOffset.UtcNow;
            var rows = await _db.ExecuteAsync(sql, priceRange);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = @"
        UPDATE sales_schema.price_ranges SET
            is_active = false,
            updated_at = @UpdatedAt
        WHERE price_range_id = @Id;
    ";

            var rows = await _db.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTimeOffset.UtcNow });
            return rows > 0;
        }
    }
}
