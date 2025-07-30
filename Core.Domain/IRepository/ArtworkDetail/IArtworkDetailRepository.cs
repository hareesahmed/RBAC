using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.ArtworkDetail
{
    public interface IArtworkDetailRepository
    {
        Task<IEnumerable<ArtworkDetails>> GetAllAsync();
        Task<ArtworkDetails> GetByExtIdAsync(Guid extId);
        Task<Guid> CreateAsync(ArtworkDetails detail);
        Task<bool> UpdateAsync(ArtworkDetails detail);
        Task<bool> DeleteAsync(Guid extId);
    }
}
