using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.ShipmentMode
{
    public class ShipmentModeRepository : IShipmentModeRepository
    {
        private readonly DapperContext _context;

        public ShipmentModeRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<int> CreateShipmentModeAsync(ShipmentModes mode)
        {
            using var connection = _context.CreateConnection();
            var query = @"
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
            return await connection.ExecuteScalarAsync<int>(query, mode);

        }

        public async Task<bool> DeleteShipmentModeAsync(Guid extId)
        {
            using var connection = _context.CreateConnection();
            var query = @"
            UPDATE core_schema.shipment_mode
            SET is_deleted = True
            WHERE ext_id = @ExtId;";

            var result = await connection.ExecuteAsync(query, new { ExtId = extId });
            return result > 0;
        }

        public async Task<IEnumerable<ShipmentModes>> GetAllShipmentModeAsync()
        {
            using var connection = _context.CreateConnection();
            var query = @"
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

            return await connection.QueryAsync<ShipmentModes>(query);
        }

        public async Task<ShipmentModes> GetByIdShipmentModeAsync(Guid extId)
        {
            using var connection = _context.CreateConnection();
            var query = @"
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

            return await connection.QueryFirstOrDefaultAsync<ShipmentModes>(query, new { ExtId = extId });
        }

        public async Task<bool> UpdateShipmentModeAsync(ShipmentModes mode)
        {
            using var connection = _context.CreateConnection();
            var query = @"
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

            var result = await connection.ExecuteAsync(query, mode);
            return result > 0;
        }
    }
}
