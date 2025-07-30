using Core.Domain.IRepository.ArtworkMaster;
using Core.Domain.Models.Entity;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.ArtworkMaster
{
    public class ArtworkMasterRepository : IArtworkMasterRepository
    {
        private readonly IDbConnection _db;

        public ArtworkMasterRepository(IDbConnection db) => _db = db;

        public async Task<IEnumerable<ArtworkMasters>> GetAllAsync()
        {
            var sql = @"
        SELECT id as Id,ext_id as ExtId, remarks, is_active as IsActive FROM core_schema.artwork_masters WHERE is_deleted = false;
        SELECT ext_id as ExtId, remarks,artwork_master_id AS ArtworkMasterId  FROM core_schema.artwork_details WHERE is_deleted = false;
            ";
            using var multi = await _db.QueryMultipleAsync(sql);
            var masters = (await multi.ReadAsync<ArtworkMasters>()).ToList();
            var details = (await multi.ReadAsync<ArtworkDetails>()).ToList();

            foreach (var master in masters)
            {
                master.ArtworkDetails = details 
                    .Where(d => d.ArtworkMasterId == master.Id)
                    .ToList();
            }
            return masters;
        }

        public async Task<ArtworkMasters?> GetByIdExtAsync(Guid extId)
        {
            var sql = @"
        SELECT id AS Id, ext_id AS ExtId, remarks, is_active AS IsActive
        FROM core_schema.artwork_masters
        WHERE is_deleted = false AND ext_id = @ExtId;

        SELECT ext_id AS ExtId, remarks, artwork_master_id AS ArtworkMasterId 
        FROM core_schema.artwork_details 
        WHERE is_deleted = false AND artwork_master_id = (
            SELECT id FROM core_schema.artwork_masters WHERE ext_id = @ExtId AND is_deleted = false
            );";
            using var multi = await _db.QueryMultipleAsync(sql, new { ExtId = extId });
            var master = await multi.ReadFirstOrDefaultAsync<ArtworkMasters>();
            if (master == null)
                return null;
            var details = (await multi.ReadAsync<ArtworkDetails>()).ToList();
            master.ArtworkDetails = details;
            return master;
        }
        public async Task<Guid> CreateAsync(ArtworkMasters master)
        {
            var sql = @"
            INSERT INTO core_schema.artwork_masters (
                ext_id, remarks, is_active, is_deleted,
                created_by, created_at, updated_by, updated_at
            )
            VALUES (
                gen_random_uuid(), @Remarks, @IsActive, false,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            )
            RETURNING ext_id;
        ";

            var now = DateTime.UtcNow;
            master.CreatedAt = now;
            master.UpdatedAt = now;
            return await _db.ExecuteScalarAsync<Guid>(sql, master);
        }

        public async Task<bool> UpdateAsync(ArtworkMasters master)
        {
            var sql = @"
            UPDATE core_schema.artwork_masters SET
                remarks = @Remarks,
                is_active = @IsActive,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId AND is_deleted = false;
        ";

            master.UpdatedAt = DateTime.UtcNow;
            return await _db.ExecuteAsync(sql, master) > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"UPDATE core_schema.artwork_masters SET is_active = false, is_deleted = true, updated_at = @UpdatedAt WHERE ext_id = @ExtId;";
            return await _db.ExecuteAsync(sql, new { ExtId = extId, UpdatedAt = DateTime.UtcNow }) > 0;
        }
    }
}
