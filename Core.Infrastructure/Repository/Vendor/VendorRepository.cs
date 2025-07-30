using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;
using Core.Infrastructure.DbConnection;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Core.Infrastructure.Repository.Vendor
{
    public class VendorRepository:IVendorRepository
    {
        private readonly DapperContext _context;

        public VendorRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vendors>> GetAllVendorsAsync()
        {
            const string sql = "SELECT * FROM core_schema.get_all_vendors_with_details();";
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<string>(sql);

            var vendors = result.Select(json => JsonSerializer.Deserialize<Vendors>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })).ToList();

            return vendors;
        }

        public async Task<Vendors> GetVendorByIdAsync(Guid extId)
        {
            using var connection= _context.CreateConnection();
            var sql = "SELECT * FROM core_schema.get_vendor_by_extid(@ExtId);";
            var json = await connection.QueryFirstOrDefaultAsync<string>(sql, new { ExtId = extId });

            if (json == null) return null;

            var vendor = JsonSerializer.Deserialize<Vendors>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return vendor;

        }

        public async Task<Guid> CreateVendorAsync(VendorDto vendor)
        {
            using var connection = _context.CreateConnection();

            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null, // preserve PascalCase for DB
                WriteIndented = false
            });

            var sql = "SELECT core_schema.create_vendor(@VendorJson::json);";

            var result = await connection.ExecuteScalarAsync<Guid>(sql, new { VendorJson = json });

            return result;
        }

        public async  Task<bool> DeleteVendorAsync(Guid extId)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
            UPDATE core_schema.vendor
              SET is_delete = true,
              is_active = false,
            updated_at = CURRENT_TIMESTAMP
            WHERE ext_id = @ExtId;";

            var rowsAffected = await connection.ExecuteAsync(sql, new { ExtId = extId});
            return rowsAffected > 0;
        }
        public async Task<bool> UpdateVendorAsync(Guid extId, VendorDto vendor)
        {
            using var connection = _context.CreateConnection();

            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });

            var sql = "SELECT core_schema.update_vendor(@ExtId::uuid, @VendorJson::json);";

            var result = await connection.ExecuteScalarAsync<bool>(sql, new { ExtId = extId, VendorJson = json });

            return result;
        }

        public async Task<bool> PatchVendorAsync(Guid extId, VendorDto vendor)
        {
            using var connection = _context.CreateConnection();

            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var sql = "SELECT core_schema.patch_vendor(@ExtId, @VendorJson::json)";

            var result = await connection.ExecuteScalarAsync<bool>(sql, new { ExtId = extId, VendorJson = json });

            return result;

        }
    }

}
