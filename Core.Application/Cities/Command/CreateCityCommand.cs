using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Cities.Command
{
    public class CreateCityCommand : IRequest<ResponseEntity<Guid>>
    {
        public int CustomerId { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string AdditionalCity1 { get; set; }
        public string AdditionalCity2 { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
