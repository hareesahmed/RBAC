using Dapper;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Infrastructure.Repository.BusinessTypes
{
    public class BusinessTypeRepository : IBusinessTypeRepository
    {
        private readonly IDbConnection _db;

        public BusinessTypeRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<BusinessType>> GetAllAsync()
        {
            var sql = @"
        SELECT 
            business_type_id AS BusinessTypeId,
            business_type_name AS BusinessTypeName,
            is_active AS IsActive,
            login_id AS LoginId,
            creation_date AS CreationDate,
            host_name AS HostName,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
        FROM sales_schema.business_types
        WHERE is_active = true;
    ";

            return await _db.QueryAsync<BusinessType>(sql);
        }

        public async Task<BusinessType> GetByIdAsync(int id)
        {
            var sql = @"
                SELECT 
                    business_type_id AS BusinessTypeId,
                    business_type_name AS BusinessTypeName,
                    is_active AS IsActive,
                    login_id AS LoginId,
                    creation_date AS CreationDate,
                    host_name AS HostName,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM sales_schema.business_types
                WHERE business_type_id = @Id AND is_active = true;
            ";

            return await _db.QueryFirstOrDefaultAsync<BusinessType>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(BusinessType businessType)
        {
            var sql = @"
                INSERT INTO sales_schema.business_types
                (business_type_name, is_active, login_id, creation_date, host_name, updated_by, updated_at)
                VALUES 
                (@BusinessTypeName, @IsActive, @LoginId, @CreationDate, @HostName, @UpdatedBy, @UpdatedAt)
                RETURNING business_type_id;
            ";

            return await _db.ExecuteScalarAsync<int>(sql, businessType);
        }
        public async Task<bool> UpdateAsync(BusinessType businessType)
        {
            var sql = @"
        UPDATE sales_schema.business_types SET
            business_type_name = @BusinessTypeName,
            is_active = @IsActive,
            login_id = @LoginId,
            host_name = @HostName,
            updated_by = @UpdatedBy,
            updated_at = @UpdatedAt
        WHERE business_type_id = @BusinessTypeId;
    ";

            businessType.UpdatedAt = DateTimeOffset.UtcNow;
            var rows = await _db.ExecuteAsync(sql, businessType);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = @"
        UPDATE sales_schema.business_types SET
            is_active = false,
            updated_at = @UpdatedAt
        WHERE business_type_id = @Id;
    ";

            var rows = await _db.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTimeOffset.UtcNow });
            return rows > 0;
        }
    }
}
