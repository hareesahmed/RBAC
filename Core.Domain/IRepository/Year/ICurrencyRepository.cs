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
        Task<IEnumerable<Year>> GetAllYearAsync();
        Task<Year?> GetYearByExtIdAsync(Guid extId);
        Task<Guid> CreateYearAsync(Year year);
        Task<bool> UpdateYearByExtIdAsync(Year year);
        Task<bool> DeleteYearByExtIdAsync(Guid extId);
    }
}
