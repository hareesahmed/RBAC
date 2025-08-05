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
    public class GetAllOrganizationsQueryHandler : IRequestHandler<GetAllOrganizationsQuery, ResponseEntity<IEnumerable<Organization>>>
    {
        private readonly IOrganizationRepository _repository;
        public GetAllOrganizationsQueryHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<ResponseEntity<IEnumerable<Organization>>> Handle(GetAllOrganizationsQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<Organization>>();

            try
            {
                var result = await _repository.GetAllOrganizationAsync();
                response.Result = result;
                response.Success = true;
                response.StatusCode = StatusCodes.Status200OK;
                response.Message = "Organizations retrieved successfully.";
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
