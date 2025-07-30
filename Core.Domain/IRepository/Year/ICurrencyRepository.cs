using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infrastructure.IRepository.Years
{
    public interface IYearRepository
    {
        Task<IEnumerable<Year>> GetAllAsync();
        Task<Year?> GetByExtIdAsync(Guid extId);
        Task<Guid> CreateAsync(Year year);
        Task<bool> UpdateAsync(Year year);
        Task<bool> DeleteAsync(Guid extId);
    }
}
