using Core.Domain.Models.Entity;

namespace Core.Domain.IRepository.Cities
{
    public interface ICityRepository
    {
        Task<IEnumerable<City>> GetAllCityAsync();
        Task<City> GetCityByExtIdAsync(Guid extId);
        Task<Guid> CreateCityAsync(City city);
        Task<bool> UpdateCityByExtIdAsync(City city);
        Task<bool> DeleteCityByExtIdAsync(Guid extId);
    }
}
