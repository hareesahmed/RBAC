using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Entity;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Contact
{
    public class ContactRepository : IContactRepository
    {
        private readonly IDbConnection _db;

        public ContactRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Contacts>> GetAllAsync()
        {
            var sql = @"
            SELECT 
                id AS Id,
                ext_id AS ExtId,
                ""Contacts name"" AS ContactName,
                ""Title"" AS Title,
                ""Company"" AS Company,
                ""CR Number"" AS CrNumber,
                ""Type"" AS Type,
                ""Email"" AS Email,
                is_active AS IsActive,
                is_deleted AS IsDeleted,
                screen_id AS ScreenId,
                ""CreatedBy"" AS CreatedBy,
                created_at AS CreatedAt,
                updated_by AS UpdatedBy,
                updated_at AS UpdatedAt
            FROM core_schema.contact
            WHERE is_active = true AND is_deleted = false;
        ";

            return await _db.QueryAsync<Contacts>(sql);
        }

        public async Task<Contacts> GetByIdAsync(Guid extId)
        {
            var sql = @"
            SELECT 
                id AS Id,
                ext_id AS ExtId,
                ""Contacts name"" AS ContactName,
                ""Title"" AS Title,
                ""Company"" AS Company,
                ""CR Number"" AS CrNumber,
                ""Type"" AS Type,
                ""Email"" AS Email,
                is_active AS IsActive,
                is_deleted AS IsDeleted,
                screen_id AS ScreenId,
                ""CreatedBy"" AS CreatedBy,
                created_at AS CreatedAt,
                updated_by AS UpdatedBy,
                updated_at AS UpdatedAt
            FROM core_schema.contact
            WHERE ext_id = @ExtId AND is_active = true AND is_deleted = false;
        ";

            return await _db.QueryFirstOrDefaultAsync<Contacts>(sql, new { ExtId = extId });
        }

        public async Task<Guid> CreateAsync(Contacts contact)
        {
            var sql = @"
            INSERT INTO core_schema.contact
            (ext_id, ""Contacts name"", ""Title"", ""Company"", ""CR Number"", ""Type"", ""Email"", is_active, is_deleted, screen_id, ""CreatedBy"", created_at, updated_by, updated_at)
            VALUES 
            (@ExtId, @ContactName, @Title, @Company, @CrNumber, @Type, @Email, @IsActive, @IsDeleted, @ScreenId, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
            RETURNING ext_id;
        ";

            return await _db.ExecuteScalarAsync<Guid>(sql, contact);
        }

        public async Task<bool> UpdateAsync(Contacts contact)
        {
            var sql = @"
            UPDATE core_schema.contact SET
                ""Contacts name"" = @ContactName,
                ""Title"" = @Title,
                ""Company"" = @Company,
                ""CR Number"" = @CrNumber,
                ""Type"" = @Type,
                ""Email"" = @Email,
                is_active = @IsActive,
                is_deleted = @IsDeleted,
                screen_id = @ScreenId,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
        ";

            var rows = await _db.ExecuteAsync(sql, contact);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
            UPDATE core_schema.contact SET
                is_deleted = true,
                is_active = false
            WHERE ext_id = @ExtId;
        ";

            var rows = await _db.ExecuteAsync(sql, new { ExtId = extId });
            return rows > 0;
        }
    }
}
