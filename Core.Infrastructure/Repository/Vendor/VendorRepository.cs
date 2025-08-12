using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;
using Core.Infrastructure.DbConnection;
using Dapper;
using System.Text.Json;

namespace Core.Infrastructure.Repository.Vendor
{
    public class VendorRepository:IVendorRepository
    {
        private readonly DapperContext _dapperContext;
        public VendorRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Vendors>> GetAllVendorsAsync()
        {
            const string getAllVendorQuery = "SELECT * FROM core_schema.get_all_vendors_with_details();";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.QueryAsync<string>(getAllVendorQuery);
            var vendors = result.Select(json => JsonSerializer.Deserialize<Vendors>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })).ToList();
            return vendors;
        }

        public async Task<Vendors> GetVendorByExtIdAsync(Guid extId)
        {
            using var connection= _dapperContext.CreateConnection();
            var getVendorByExtIdQuery = "SELECT * FROM core_schema.get_vendor_by_extid(@ExtId);";
            var json = await connection.QueryFirstOrDefaultAsync<string>(getVendorByExtIdQuery, new { ExtId = extId });
            if (json == null) return null;
            var vendor = JsonSerializer.Deserialize<Vendors>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return vendor;
        }

        public async Task<Guid> CreateVendorAsync(VendorDto vendor)
        {
            using var connection = _dapperContext.CreateConnection();
            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null, // preserve PascalCase for DB
                WriteIndented = false
            });
            var insertVendorQuery = "SELECT core_schema.create_vendor(@VendorJson::json);";
            var result = await connection.ExecuteScalarAsync<Guid>(insertVendorQuery, new { VendorJson = json });
            return result;
        }

        public async  Task<bool> DeleteVendorByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteVendorQuery = @"
            UPDATE core_schema.vendor
              SET is_delete = true,
              is_active = false,
            updated_at = CURRENT_TIMESTAMP
            WHERE ext_id = @ExtId;";

            var result = await connection.ExecuteAsync(deleteVendorQuery, new { ExtId = extId});
            return result > 0;
        }
        public async Task<bool> UpdateVendorByExtIdAsync(Guid extId, VendorDto vendor)
        {
            using var connection = _dapperContext.CreateConnection();
            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
            var updateVendorByExtIdQuery = "SELECT core_schema.update_vendor(@ExtId::uuid, @VendorJson::json);";
            var result = await connection.ExecuteScalarAsync<bool>(updateVendorByExtIdQuery, new { ExtId = extId, VendorJson = json });
            return result;
        }

        public async Task<bool> PatchVendorByExtIdAsync(Guid extId, VendorDto vendor)
        {
            using var connection = _dapperContext.CreateConnection();
            var json = JsonSerializer.Serialize(vendor, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var patchVendorQuery = "SELECT core_schema.patch_vendor(@ExtId, @VendorJson::json)";
            var result = await connection.ExecuteScalarAsync<bool>(patchVendorQuery, new { ExtId = extId, VendorJson = json });

            return result;

        }
    }
}
