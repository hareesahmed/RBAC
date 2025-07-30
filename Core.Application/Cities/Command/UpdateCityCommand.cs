using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Cities.Command
{
    public class UpdateCityCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int CustomerId { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string AdditionalCity1 { get; set; }
        public string AdditionalCity2 { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
