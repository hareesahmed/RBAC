using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Organizations.QueryHandlers
{
    public class GetOrganizationByExtIdQueryHandler : IRequestHandler<GetOrganizationByExtIdQuery, ResponseEntity<Organization?>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public GetOrganizationByExtIdQueryHandler(IOrganizationRepository organizationRepository) => _organizationRepository = organizationRepository;

        public async Task<ResponseEntity<Organization?>> Handle(GetOrganizationByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _organizationRepository.GetOrganizationByExtIdAsync(request.ExtId);
                return new ResponseEntity<Organization?>
                {
                    Result = response,
                    Success = response != null,
                    StatusCode = response != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = response != null ? "Organization retrieved successfully." : "Organization not found."
                };
              
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Organization?>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error occurred: {ex.Message}"
                };
            }
        }
    }
}
