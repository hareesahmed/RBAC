using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using Dapper;
using System.Data;

namespace Core.Infrastructure.Repository.Years
{
    public class YearRepository : IYearRepository
    {
        private readonly IDbConnection _db;

        public YearRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Year>> GetAllAsync()
        {
            var sql = @"SELECT id,ext_id as ExtId, year_number as YearNumber, start_date as StartDate, end_date as EndDate, year_type as YearType, status, 
                is_current_year as IsCurrentYear FROM core_schema.year WHERE is_deleted = false";
            return await _db.QueryAsync<Year>(sql);
        }

        public async Task<Year?> GetByExtIdAsync(Guid extId)
        {
            var sql = @"SELECT id,ext_id as ExtId, year_number as YearNumber, start_date as StartDate, end_date as EndDate, year_type as YearType, status, 
                is_current_year as IsCurrentYear FROM core_schema.year WHERE ext_id = @ExtId AND is_deleted = false";
            return await _db.QueryFirstOrDefaultAsync<Year>(sql, new { ExtId = extId });
        }

        public async Task<Guid> CreateAsync(Year year)
        {
            var sql = @"
            INSERT INTO core_schema.year (
                ext_id, year_number, start_date, end_date, year_type, status, 
                is_current_year, is_active, screen_id, is_deleted,
                ""CreatedBy"", created_at, updated_by, updated_at
            )
            VALUES (
                @ExtId, @YearNumber, @StartDate, @EndDate, @YearType, @Status,
                @IsCurrentYear, @IsActive, @ScreenId, false,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            )
            RETURNING ext_id;
            ";

            year.ExtId = Guid.NewGuid();
            year.CreatedAt = DateTime.UtcNow;
            year.UpdatedAt = DateTime.UtcNow;
            return await _db.ExecuteScalarAsync<Guid>(sql, year);
        }

        public async Task<bool> UpdateAsync(Year year)
        {
            var sql = @"
            UPDATE core_schema.year SET
                year_number = @YearNumber,
                start_date = @StartDate,
                end_date = @EndDate,
                year_type = @YearType,
                status = @Status,
                is_current_year = @IsCurrentYear,
                is_active = @IsActive,
                screen_id = @ScreenId,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId AND is_deleted = false;
        ";

            year.UpdatedAt = DateTime.UtcNow;

            var rows = await _db.ExecuteAsync(sql, year);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
            UPDATE core_schema.year SET 
                is_deleted = true,
                is_active=false,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
            ";

            var rows = await _db.ExecuteAsync(sql, new { ExtId = extId, UpdatedAt = DateTime.UtcNow });
            return rows > 0;
        }
    }
}
