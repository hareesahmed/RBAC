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
    public class GetOrganizationByIdQueryHandler : IRequestHandler<GetOrganizationByIdQuery, ResponseEntity<Organization?>>
    {
        private readonly IOrganizationRepository _repository;

        public GetOrganizationByIdQueryHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Organization?>> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Organization?>();
            try
            {
                var result = await _repository.GetByIdOrganizationAsync(request.ExtId);
                response.Result = result;
                response.Success = result != null;
                response.StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound;
                response.Message = result != null ? "Organization retrieved successfully." : "Organization not found.";
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error occurred: {ex.Message}";
            }
            return response;
        }
    }
}
