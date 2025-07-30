using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.Vendor
{
    public interface IVendorRepository
    {
        Task<IEnumerable<Vendors>> GetAllVendorsAsync();
        Task<Vendors> GetVendorByIdAsync(Guid extId);
        Task<Guid> CreateVendorAsync(VendorDto vendor);
        Task<bool> UpdateVendorAsync(Guid extId, VendorDto vendor);
        Task<bool> PatchVendorAsync(Guid extId, VendorDto vendor);
        Task<bool> DeleteVendorAsync(Guid extId);
    }

}
