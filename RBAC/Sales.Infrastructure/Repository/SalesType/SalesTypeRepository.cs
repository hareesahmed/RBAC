using Dapper;
using Sales.Domain.IRepository.SalesType;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Infrastructure.Repository.SalesType
{
    public class SalesTypeRepository : ISalesTypeRepository
    {
        private readonly IDbConnection _db;

        public SalesTypeRepository(IDbConnection db)
        {
            _db = db;
        }
        public async Task<IEnumerable<SalesTypes>> GetAllAsync()
        {
            var sql = @"
            SELECT 
                sales_type_id AS SalesTypeId,
                sales_type_name AS SalesTypeName,
                is_active AS IsActive,
                login_id AS LoginId,
                creation_date AS CreationDate,
                host_name AS HostName,
                updated_by AS UpdatedBy,
                updated_at AS UpdatedAt
            FROM sales_schema.sales_types
            WHERE is_active = true;
        ";
            return await _db.QueryAsync<SalesTypes>(sql);
        }

        public async Task<SalesTypes> GetByIdAsync(int id)
        {
            var sql = @"
                SELECT 
                    sales_type_id AS SalesTypeId,
                    sales_type_name AS SalesTypeName,
                    is_active AS IsActive,
                    login_id AS LoginId,
                    creation_date AS CreationDate,
                    host_name AS HostName,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM sales_schema.sales_types
                WHERE sales_type_id = @Id AND is_active = true;
            ";
            return await _db.QueryFirstOrDefaultAsync<SalesTypes>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(SalesTypes salesType)
        {
            var sql = @"
                INSERT INTO sales_schema.sales_types (
                    sales_type_name,
                    is_active,
                    login_id,
                    creation_date,
                    host_name,
                    updated_by,
                    updated_at
                )
                VALUES (
                    @SalesTypeName,
                    @IsActive,
                    @LoginId,
                    @CreationDate,
                    @HostName,
                    @UpdatedBy,
                    @UpdatedAt
                )
                RETURNING sales_type_id;
            ";

            salesType.CreationDate = salesType.UpdatedAt = DateTimeOffset.UtcNow;

            return await _db.ExecuteScalarAsync<int>(sql, salesType);
        }

        public async Task<bool> UpdateAsync(SalesTypes salesType)
        {
            var sql = @"
        UPDATE sales_schema.sales_types SET
            sales_type_name = @SalesTypeName,
            is_active = @IsActive,
            login_id = @LoginId,
            host_name = @HostName,
            updated_by = @UpdatedBy,
            updated_at = @UpdatedAt
        WHERE sales_type_id = @SalesTypeId;
    ";

            salesType.UpdatedAt = DateTimeOffset.UtcNow;
            var rows = await _db.ExecuteAsync(sql, salesType);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = @"
        UPDATE sales_schema.sales_types SET
            is_active = false,
            updated_at = @UpdatedAt
        WHERE sales_type_id = @Id;
    ";

            var rows = await _db.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTimeOffset.UtcNow });
            return rows > 0;
        }

    }
}

