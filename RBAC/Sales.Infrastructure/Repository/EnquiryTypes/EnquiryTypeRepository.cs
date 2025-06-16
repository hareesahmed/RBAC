using Dapper;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Infrastructure.Repository.EnquiryTypes
{
    public class EnquiryTypeRepository : IEnquiryTypeRepository
    {
        private readonly IDbConnection _db;

        public EnquiryTypeRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<EnquiryType>> GetAllAsync()
        {
            var sql = @"
                SELECT 
                    enquiry_type_id AS EnquiryTypeId,
                    enquiry_type_name AS EnquiryTypeName,
                    is_active AS IsActive,
                    login_id AS LoginId,
                    creation_date AS CreationDate,
                    host_name AS HostName,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM sales_schema.enquiry_types
                WHERE is_active = true;
            ";
            return await _db.QueryAsync<EnquiryType>(sql);
        }

        public async Task<EnquiryType> GetByIdAsync(int id)
        {
            var sql = @"
                SELECT 
                    enquiry_type_id AS EnquiryTypeId,
                    enquiry_type_name AS EnquiryTypeName,
                    is_active AS IsActive,
                    login_id AS LoginId,
                    creation_date AS CreationDate,
                    host_name AS HostName,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM sales_schema.enquiry_types
                WHERE enquiry_type_id = @Id AND is_active = true;
            ";
            return await _db.QueryFirstOrDefaultAsync<EnquiryType>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(EnquiryType enquiryType)
        {
            var sql = @"
                INSERT INTO sales_schema.enquiry_types (
                    enquiry_type_name,
                    is_active,
                    login_id,
                    creation_date,
                    host_name,
                    updated_by,
                    updated_at
                )
                VALUES (
                    @EnquiryTypeName,
                    @IsActive,
                    @LoginId,
                    @CreationDate,
                    @HostName,
                    @UpdatedBy,
                    @UpdatedAt
                )
                RETURNING enquiry_type_id;
            ";

            enquiryType.CreationDate = enquiryType.UpdatedAt = DateTimeOffset.UtcNow;
            return await _db.ExecuteScalarAsync<int>(sql, enquiryType);
        }

        public async Task<bool> UpdateAsync(EnquiryType enquiryType)
        {
            var sql = @"
                UPDATE sales_schema.enquiry_types SET
                    enquiry_type_name = @EnquiryTypeName,
                    is_active = @IsActive,
                    login_id = @LoginId,
                    host_name = @HostName,
                    updated_by = @UpdatedBy,
                    updated_at = @UpdatedAt
                WHERE enquiry_type_id = @EnquiryTypeId AND is_active = true;
            ";

            enquiryType.UpdatedAt = DateTimeOffset.UtcNow;
            var rows = await _db.ExecuteAsync(sql, enquiryType);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = @"
                UPDATE sales_schema.enquiry_types SET 
                    is_active = false, 
                    updated_at = @UpdatedAt 
                WHERE enquiry_type_id = @Id;
            ";
            var rows = await _db.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTimeOffset.UtcNow });
            return rows > 0;
        }
    }
}
