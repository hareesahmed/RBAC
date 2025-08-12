using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Core.Infrastructure.IRepository.Years;
using Dapper;

namespace Core.Infrastructure.Repository.Years
{
    public class YearRepository : IYearRepository
    {
        private readonly DapperContext _dapperContext;
        public YearRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Year>> GetAllYearAsync()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllYear = @"SELECT id,ext_id as ExtId, year_number as YearNumber, start_date as StartDate, end_date as EndDate, year_type as YearType, status, 
                is_current_year as IsCurrentYear FROM core_schema.year WHERE is_deleted = false";
            return await connection.QueryAsync<Year>(getAllYear);
        }

        public async Task<Year?> GetYearByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getYearByExtIdQuery = @"SELECT id as Id,ext_id as ExtId, year_number as YearNumber, start_date as StartDate, end_date as EndDate, year_type as YearType, status, 
                is_current_year as IsCurrentYear FROM core_schema.year WHERE ext_id = @ExtId AND is_deleted = false";
            return await connection.QueryFirstOrDefaultAsync<Year>(getYearByExtIdQuery, new { ExtId = extId });
        }

        public async Task<Guid> CreateYearAsync(Year year)
        {
            using var connection = _dapperContext.CreateConnection();
            var insertYearQuery = @"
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
            return await connection.ExecuteScalarAsync<Guid>(insertYearQuery, year);
        }

        public async Task<bool> UpdateYearByExtIdAsync(Year year)
        {
            using var connection = _dapperContext.CreateConnection();
            var updateYearQuery = @"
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
            var result = await connection.ExecuteAsync(updateYearQuery, year);
            return result > 0;
        }

        public async Task<bool> DeleteYearByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteYearQuery = @"
            UPDATE core_schema.year SET 
                is_deleted = true,
                is_active=false,
                updated_at =Now()
            WHERE ext_id = @ExtId;
            ";
            var result = await connection.ExecuteAsync(deleteYearQuery, new { ExtId = extId});
            return result > 0;
        }
    }
}
