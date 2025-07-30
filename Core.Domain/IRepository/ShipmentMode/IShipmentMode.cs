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
        Task<ShipmentModes> GetByIdShipmentModeAsync(Guid extId);
        Task<int> CreateShipmentModeAsync(ShipmentModes mode);
        Task<bool> UpdateShipmentModeAsync(ShipmentModes mode);
        Task<bool> DeleteShipmentModeAsync(Guid extId);
    }

}
