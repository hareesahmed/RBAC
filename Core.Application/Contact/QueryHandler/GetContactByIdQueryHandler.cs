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
    public class GetContactByIdQueryHandler : IRequestHandler<GetContactByIdQuery, ResponseEntity<Contacts>>
    {
        private readonly IContactRepository _repository;

        public GetContactByIdQueryHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<Contacts>> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Contacts>();
            try
            {
                var data = await _repository.GetByIdAsync(request.extId);

                if (data == null)
                    throw new Exception("Contacts not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Contacts retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving Contacts: {ex.Message}";
            }
            return response;
        }
    }
}
