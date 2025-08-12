using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.IRepository.ShipmentMode
{
    public interface IShipmentModeRepository
    {
        Task<IEnumerable<ShipmentModes>> GetAllShipmentModeAsync();
        Task<ShipmentModes> GetShipmentModeByExtIdAsync(Guid extId);
        Task<int> CreateShipmentModeAsync(ShipmentModes mode);
        Task<bool> UpdateShipmentModeByExtIdAsync(ShipmentModes mode);
        Task<bool> DeleteShipmentModeByExtIdAsync(Guid extId);
    }

}
