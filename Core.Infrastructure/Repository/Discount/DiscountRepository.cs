using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Discount
{
    public class DiscountRepository : IDiscountRepository
    {
        private readonly DapperContext _context;

        public DiscountRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> CreateDiscountAsync(Discounts discount)
        {
            const string sql = @"
            INSERT INTO core_schema.discount (
                ext_id, ""Customer_id"", ""Product_id"", ""Group"", ""Company"",
               ""Cash"", ""Credit Discount %"", ""Less By %"", ""Rs (Qty)"",
                ""Discount Amount"", ""Cash Discount %"", ""Discount Selection"",
                ""Approved By"", ""Remarks"", is_active, screen_id, is_deleted,
                ""CreatedBy"", created_at, updated_by, updated_at
            )
            VALUES (
                @ExtId, @CustomerId, @ProductId, @Group, @Company,
                @Cash, @CreditDiscountPercent, @LessByPercent, @RsQty,
                @DiscountAmount, @CashDiscountPercent, @DiscountSelection,
                @ApprovedBy, @Remarks, @IsActive, @ScreenId, @IsDeleted,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            )
            RETURNING id;
        ";

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sql, discount);
        }

        public async Task<Discounts> GetDiscountByIdAsync(Guid extId)
        {
            const string sql = @"
            SELECT 
                id AS Id, ext_id AS ExtId, ""Customer_id"" AS CustomerId, ""Product_id"" AS ProductId,
                ""Group"" AS ""Group"", ""Company"" AS Company, ""Cash"" AS Cash,
                ""Credit Discount %"" AS CreditDiscountPercent, ""Less By %"" AS LessByPercent,
                ""Rs (Qty)"" AS RsQty, ""Discount Amount"" AS DiscountAmount,
                ""Cash Discount %"" AS CashDiscountPercent, ""Discount Selection"" AS DiscountSelection,
                ""Approved By"" AS ApprovedBy, ""Remarks"" AS Remarks,
                is_active AS IsActive, screen_id AS ScreenId, is_deleted AS IsDeleted,
                ""CreatedBy"" AS CreatedBy, created_at AS CreatedAt,
                updated_by AS UpdatedBy, updated_at AS UpdatedAt
            FROM core_schema.discount
            WHERE ext_id = @ExtId AND is_deleted = FALSE AND is_active = TRUE;
        ";

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Discounts>(sql, new { ExtId = extId });
        }

        public async Task<IEnumerable<Discounts>> GetAllDiscountsAsync()
        {
            const string sql = @"
            SELECT 
                id AS Id, ext_id AS ExtId, ""Customer_id"" AS CustomerId, ""Product_id"" AS ProductId,
                ""Group"" AS Group, ""Company"" AS Company, ""Cash"" AS Cash,
                ""Credit Discount %"" AS CreditDiscountPercent, ""Less By %"" AS LessByPercent,
                ""Rs (Qty)"" AS RsQty, ""Discount Amount"" AS DiscountAmount,
                ""Cash Discount %"" AS CashDiscountPercent, ""Discount Selection"" AS DiscountSelection,
                ""Approved By"" AS ApprovedBy, ""Remarks"" AS Remarks,
                is_active AS IsActive, screen_id AS ScreenId, is_deleted AS IsDeleted,
                ""CreatedBy"" AS CreatedBy, created_at AS CreatedAt,
                updated_by AS UpdatedBy, updated_at AS UpdatedAt
            FROM core_schema.discount
            WHERE is_deleted = FALSE AND is_active = TRUE;
        ";

            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Discounts>(sql);
        }

        public async Task<bool> UpdateDiscountAsync(Discounts discount)
        {
            const string sql = @"
            UPDATE core_schema.discount SET
                ""Customer_id"" = @CustomerId,
                 ""Product_id"" = @ProductId,
                ""Group"" = @Group,
                ""Company"" = @Company,
                ""Cash"" = @Cash,
                ""Credit Discount %"" = @CreditDiscountPercent,
                ""Less By %"" = @LessByPercent,
                ""Rs (Qty)"" = @RsQty,
                ""Discount Amount"" = @DiscountAmount,
                ""Cash Discount %"" = @CashDiscountPercent,
                ""Discount Selection"" = @DiscountSelection,
                ""Approved By"" = @ApprovedBy,
                ""Remarks"" = @Remarks,
                is_active = @IsActive,
                screen_id = @ScreenId,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
        ";

            using var connection = _context.CreateConnection();
            var result = await connection.ExecuteAsync(sql, discount);
            return result > 0;
        }

        public async Task<bool> DeleteDiscountAsync(Guid extId)
        {
            const string sql = "UPDATE core_schema.discount SET is_deleted = TRUE WHERE ext_id = @ExtId";

            using var connection = _context.CreateConnection();
            var result = await connection.ExecuteAsync(sql, new { ExtId = extId });
            return result > 0;
        }
    }
}
