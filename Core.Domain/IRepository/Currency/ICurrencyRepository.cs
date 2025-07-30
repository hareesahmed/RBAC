using Core.Domain.Models.Entity;

namespace IRepository.Currencies
{
    public interface ICurrencyRepository
    {
        Task<IEnumerable<Currency>> GetAllAsync();
        Task<Currency?> GetByExtIdAsync(Guid extId);
        Task<Guid> CreateAsync(Currency currency);
        Task<bool> UpdateAsync(Currency currency);
        Task<bool> DeleteAsync(Guid extId);
    }
}
