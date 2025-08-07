using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Organizations.QueryHandlers
{
    public class GetAllOrganizationsQueryHandler : IRequestHandler<GetAllOrganizationsQuery, ResponseEntity<IEnumerable<Organization>>>
    {
        private readonly IOrganizationRepository _organizationRepository;
        public GetAllOrganizationsQueryHandler(IOrganizationRepository organizationRepository) => _organizationRepository = organizationRepository;

        public async Task<ResponseEntity<IEnumerable<Organization>>> Handle(GetAllOrganizationsQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var response = await _organizationRepository.GetAllOrganizationAsync();
                return new ResponseEntity<IEnumerable<Organization>>
                {
                    Result = response,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Organizations retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Organization>>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error occurred while retrieving organizations: {ex.Message}"
                };
            }
        }
    }
}
