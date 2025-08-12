using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;

namespace Core.Domain.IRepository.Vendor
{
    public interface IVendorRepository
    {
        Task<IEnumerable<Vendors>> GetAllVendorsAsync();
        Task<Vendors> GetVendorByExtIdAsync(Guid extId);
        Task<Guid> CreateVendorAsync(VendorDto vendor);
        Task<bool> UpdateVendorByExtIdAsync(Guid extId, VendorDto vendor);
        Task<bool> PatchVendorByExtIdAsync(Guid extId, VendorDto vendor);
        Task<bool> DeleteVendorByExtIdAsync(Guid extId);
    }
}
