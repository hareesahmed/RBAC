using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.ArtworkMaster
{
    public interface IArtworkMasterRepository
    {
        Task<IEnumerable<ArtworkMasters>> GetAllAsync();
        Task<ArtworkMasters?> GetByIdExtAsync(Guid extId);
        Task<Guid> CreateAsync(ArtworkMasters master);
        Task<bool> UpdateAsync(ArtworkMasters master);
        Task<bool> DeleteAsync(Guid extId);
    }
}
