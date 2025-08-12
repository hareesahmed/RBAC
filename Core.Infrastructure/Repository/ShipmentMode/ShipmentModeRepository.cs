using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.ShipmentMode
{
    public class ShipmentModeRepository : IShipmentModeRepository
    {
        private readonly DapperContext _dapperContext;
        public ShipmentModeRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }
        public async Task<int> CreateShipmentModeAsync(ShipmentModes mode)
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllShipmentModeQuery = @"
            INSERT INTO core_schema.shipment_mode (
                ext_id, mode_code, mode_name, description,
                category, is_active, screen_id,is_deleted,
                created_at, updated_at, created_by, updated_by
            )
            VALUES (
                gen_random_uuid(), @ModeCode, @ModeName, @Description,
                @Category, @IsActive, @ScreenId,@IsDeleted,
                @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy
            )
            RETURNING shipment_mode_id;";
            return await connection.ExecuteScalarAsync<int>(getAllShipmentModeQuery, mode);

        }

        public async Task<bool> DeleteShipmentModeByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteShipmentModeQuery = @"
            UPDATE core_schema.shipment_mode
            SET is_deleted = True
            WHERE ext_id = @ExtId;";
            var result = await connection.ExecuteAsync(deleteShipmentModeQuery, new { ExtId = extId });
            return result > 0;
        }

        public async Task<IEnumerable<ShipmentModes>> GetAllShipmentModeAsync()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllShipmentModeQuery = @"
            SELECT 
                shipment_mode_id AS ShipmentModeId,
                ext_id AS ExtId,
                mode_code AS ModeCode,
                mode_name AS ModeName,
                description AS Description,
                category AS Category,
                is_active AS IsActive,
                is_deleted AS IsDeleted,
                screen_id AS ScreenId,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt,
                created_by AS CreatedBy,
                updated_by AS UpdatedBy
            FROM core_schema.shipment_mode
            WHERE is_active = true";

            return await connection.QueryAsync<ShipmentModes>(getAllShipmentModeQuery);
        }

        public async Task<ShipmentModes> GetShipmentModeByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getShipmentModeByExtIdQuery = @"
            SELECT 
                shipment_mode_id AS ShipmentModeId,
                ext_id AS ExtId,
                mode_code AS ModeCode,
                mode_name AS ModeName,
                description AS Description,
                category AS Category,
                is_active AS IsActive,
                is_deleted AS IsDeleted,
                screen_id AS ScreenId,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt,
                created_by AS CreatedBy,
                updated_by AS UpdatedBy
            FROM core_schema.shipment_mode
            WHERE ext_id = @ExtId AND is_active = true";
            return await connection.QueryFirstOrDefaultAsync<ShipmentModes>(getShipmentModeByExtIdQuery, new { ExtId = extId });
        }

        public async Task<bool> UpdateShipmentModeByExtIdAsync(ShipmentModes mode)
        {
            using var connection = _dapperContext.CreateConnection();
            var updateShipmentModeQuery = @"
            UPDATE core_schema.shipment_mode
            SET 
                mode_code = @ModeCode,
                mode_name = @ModeName,
                description = @Description,
                category = @Category,
                is_active = @IsActive,
                screen_id = @ScreenId,
                updated_at = @UpdatedAt,
                updated_by = @UpdatedBy
            WHERE ext_id = @ExtId;";
            var result = await connection.ExecuteAsync(updateShipmentModeQuery, mode);
            return result > 0;
        }
    }
}
