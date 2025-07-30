using Core.Application.BusinessTypes.Queries;
using Core.Application.Contact.Queries;
using Core.Domain.IRepository.BusinessTypes;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.QueryHandler
{
    public class GetAllContactQueryHandler : IRequestHandler<GetAllContactQuery, ResponseEntity<IEnumerable<Contacts>>>
    {
        private readonly IContactRepository _repository;

        public GetAllContactQueryHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<IEnumerable<Contacts>>> Handle(GetAllContactQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetAllAsync();

                return new ResponseEntity<IEnumerable<Contacts>>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Contacts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Contacts>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving Contacts: {ex.Message}"
                };
            }
        }
    }
}
