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
        Task<IEnumerable<Country>> GetAllCountryAsync();
        Task<Country> GetCountryByExtIdAsync(Guid extId);
        Task<Guid> CreateCountryAsync(Country country);
        Task<bool> UpdateCountryByExtIdAsync(Country country);
        Task<bool> DeleteCountryByExtIdAsync(Guid extId);
    }
}
