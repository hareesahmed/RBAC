using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.Countries
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetAllAsync();
        Task<Country> GetByExtIdAsync(Guid extId);
        Task<Guid> CreateAsync(Country country);
        Task<bool> UpdateAsync(Country country);
        Task<bool> DeleteAsync(Guid extId);
    }
}
