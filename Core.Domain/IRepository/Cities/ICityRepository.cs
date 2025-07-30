using Core.Domain.Models.Entity;

namespace Core.Domain.IRepository.Cities
{
    public interface ICityRepository
    {
        Task<IEnumerable<City>> GetAllAsync();
        Task<City> GetByIdAsync(Guid extId);
        Task<Guid> CreateAsync(City city);
        Task<bool> UpdateAsync(City city);
        Task<bool> DeleteAsync(Guid extId);
    }
}
