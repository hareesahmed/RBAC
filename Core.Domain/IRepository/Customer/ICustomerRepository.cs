using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.Customer
{
    public interface ICustomerRepository
    {
        Task<int> CreateCustomerAsync(Customers customer);
        Task<Customers> GetCustomerByExtIdAsync(Guid extId);
        Task<IEnumerable<Customers>> GetAllCustomersAsync();
        Task<bool> UpdateCustomerByExtIdAsync(Customers customer);
        Task<bool> DeleteCustomerByExtIdAsync(Guid extId);
    }
}
