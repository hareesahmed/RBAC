using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.PriceType
{
    public class PriceTypeRepository : IPriceTypeRepository
    {
        private readonly DapperContext _dapperContext;
        public PriceTypeRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<int> CreatePriceTypeAsync(PriceTypes priceType)
        {
            const string insertPriceTypeQuery = @"
            INSERT INTO core_schema.price_type (
                ext_id, ""Product / Item"", ""Description"", ""UoM"",
                ""General Price"", ""Customer Price"", ""Location Price"", ""VAT"",
                is_active, screen_id, is_deleted,
                ""CreatedBy"", created_at, updated_by, updated_at
            )
            VALUES (
                @ExtId, @ProductOrItem, @Description, @UoM,
                @GeneralPrice, @CustomerPrice, @LocationPrice, @VAT,
                @IsActive, @ScreenId, @IsDeleted,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            )
            RETURNING id;
        ";

            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(insertPriceTypeQuery, priceType);
        }

        public async Task<PriceTypes> GetPriceTypeByExtIdAsync(Guid extId)
        {
            const string getPriceTypeByExtIdQuery = @"
            SELECT 
                id AS Id, ext_id AS ExtId,
                ""Product / Item"" AS ProductOrItem, ""Description"" AS Description,
                ""UoM"" AS UoM, ""General Price"" AS GeneralPrice,
                ""Customer Price"" AS CustomerPrice, ""Location Price"" AS LocationPrice,
                ""VAT"" AS VAT, is_active AS IsActive,
                screen_id AS ScreenId, is_deleted AS IsDeleted,
                ""CreatedBy"" AS CreatedBy, created_at AS CreatedAt,
                updated_by AS UpdatedBy, updated_at AS UpdatedAt
            FROM core_schema.price_type
            WHERE ext_id = @ExtId AND is_deleted = FALSE AND is_active = TRUE;
        ";

            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<PriceTypes>(getPriceTypeByExtIdQuery, new { ExtId = extId });
        }

        public async Task<IEnumerable<PriceTypes>> GetAllPriceTypesAsync()
        {
            const string getAllPriceTypeQuery = @"
            SELECT 
                id AS Id, ext_id AS ExtId,
                ""Product / Item"" AS ProductOrItem, ""Description"" AS Description,
                ""UoM"" AS UoM, ""General Price"" AS GeneralPrice,
                ""Customer Price"" AS CustomerPrice, ""Location Price"" AS LocationPrice,
                ""VAT"" AS VAT, is_active AS IsActive,
                screen_id AS ScreenId, is_deleted AS IsDeleted,
                ""CreatedBy"" AS CreatedBy, created_at AS CreatedAt,
                updated_by AS UpdatedBy, updated_at AS UpdatedAt
            FROM core_schema.price_type
            WHERE is_deleted = FALSE AND is_active = TRUE;
        ";

            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<PriceTypes>(getAllPriceTypeQuery);
        }

        public async Task<bool> UpdatePriceTypeByExtIdAsync(PriceTypes priceType)
        {
            const string updatePriceTypeQuery = @"
            UPDATE core_schema.price_type SET
                ""Product / Item"" = @ProductOrItem,
                ""Description"" = @Description,
                ""UoM"" = @UoM,
                ""General Price"" = @GeneralPrice,
                ""Customer Price"" = @CustomerPrice,
                ""Location Price"" = @LocationPrice,
                ""VAT"" = @VAT,
                is_active = @IsActive,
                screen_id = @ScreenId,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
        ";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(updatePriceTypeQuery, priceType);
            return result > 0;
        }

        public async Task<bool> DeletePriceTypeByExtIdAsync(Guid extId)
        {
            const string deletePriceTypeQuery = "UPDATE core_schema.price_type SET is_deleted = TRUE WHERE ext_id = @ExtId";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(deletePriceTypeQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
