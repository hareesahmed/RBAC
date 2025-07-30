using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.Models.Entity;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.ArtworkDetail
{
    public class ArtworkDetailRepository : IArtworkDetailRepository
    {
        private readonly IDbConnection _db;

        public ArtworkDetailRepository(IDbConnection db) => _db = db;

        public async Task<IEnumerable<ArtworkDetails>> GetAllAsync()
        {
            var sql = @"SELECT ext_id, artwork_master_id, remarks, is_active FROM core_schema.artwork_details WHERE is_active = true AND is_deleted = false;";
            return await _db.QueryAsync<ArtworkDetails>(sql);
        }

        public async Task<ArtworkDetails> GetByExtIdAsync(Guid extId)
        {
            var sql = @"SELECT ext_id, artwork_master_id, remarks, is_active FROM core_schema.artwork_details WHERE ext_id = @ExtId AND is_active = true AND is_deleted = false;";
            return await _db.QueryFirstOrDefaultAsync<ArtworkDetails>(sql, new { ExtId = extId });
        }

        public async Task<Guid> CreateAsync(ArtworkDetails detail)
        {
            var sql = @"
            INSERT INTO core_schema.artwork_details (
                ext_id, artwork_master_id, remarks, is_active, is_deleted,
                created_by, created_at, updated_by, updated_at
            )
            VALUES (
                gen_random_uuid(), @ArtworkMasterId, @Remarks, @IsActive, false,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            )
            RETURNING ext_id;
        ";

            var now = DateTime.UtcNow;
            detail.CreatedAt = now;
            detail.UpdatedAt = now;

            return await _db.ExecuteScalarAsync<Guid>(sql, detail);
        }

        public async Task<bool> UpdateAsync(ArtworkDetails detail)
        {
            var sql = @"
            UPDATE core_schema.artwork_details SET
                remarks = @Remarks,
                is_active = @IsActive,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId AND is_deleted = false;
        ";

            detail.UpdatedAt = DateTime.UtcNow;
            return await _db.ExecuteAsync(sql, detail) > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"UPDATE core_schema.artwork_details SET is_active = false, is_deleted = true, updated_at = @UpdatedAt WHERE ext_id = @ExtId;";
            return await _db.ExecuteAsync(sql, new { ExtId = extId, UpdatedAt = DateTime.UtcNow }) > 0;
        }
    }
}
