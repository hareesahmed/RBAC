using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.Contact
{
    public class ContactRepository : IContactRepository
    {
        private readonly DapperContext _dapperContext;
        public ContactRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Contacts>> GetAllContactAsync()
        {
            var getAllContactQuery = @"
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

            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<Contacts>(getAllContactQuery);
        }

        public async Task<Contacts> GetContactByExtIdAsync(Guid extId)
        {
            var getContactbyExtIdQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Contacts>(getContactbyExtIdQuery,extId);
        }

        public async Task<Guid> CreateContactAsync(Contacts contact)
        {
            var createContectQuery = @"
            INSERT INTO core_schema.contact
            (ext_id, ""Contacts name"", ""Title"", ""Company"", ""CR Number"", ""Type"", ""Email"", is_active, is_deleted, screen_id, ""CreatedBy"", created_at, updated_by, updated_at)
            VALUES 
            (@ExtId, @ContactName, @Title, @Company, @CrNumber, @Type, @Email, @IsActive, @IsDeleted, @ScreenId, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)
            RETURNING ext_id;
        ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(createContectQuery,contact);
        }

        public async Task<bool> UpdateContactByExtIdAsync(Contacts contact)
        {
            var updateContactQuery = @"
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
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(updateContactQuery, contact);
        }

        public async Task<bool> DeleteContactByExtIdAsync(Guid extId)
        {
            var deleteContactQuery = @"
            UPDATE core_schema.contact SET
                is_deleted = true,
                is_active = false
            WHERE ext_id = @ExtId;
        ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<bool>(deleteContactQuery, extId);
        }
    }
}
