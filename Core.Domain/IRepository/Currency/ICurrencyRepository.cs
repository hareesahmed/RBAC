using Core.Domain.Models.Entity;

namespace IRepository.Currencies
{
    public interface ICurrencyRepository
    {
        Task<IEnumerable<Currency>> GetAllCurrencyAsync();
        Task<Currency?> GetCurrencyByExtIdAsync(Guid extId);
        Task<Guid> CreateCurrencyAsync(Currency currency);
        Task<bool> UpdateCurrencyByExtIdAsync(Currency currency);
        Task<bool> DeleteCurrencyAsync(Guid extId);
    }
}
