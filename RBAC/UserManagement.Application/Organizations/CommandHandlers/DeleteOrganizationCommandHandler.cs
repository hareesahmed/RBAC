using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class DeleteOrganizationCommandHandler : IRequestHandler<DeleteOrganizationCommand, ResponseEntity<bool>>
    {
        private readonly IOrganizationRepository _repository;

        public DeleteOrganizationCommandHandler(IOrganizationRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<bool>();

            try
            {
                var success = await _repository.DeleteOrganizationAsync(request.ExtId);
                response.Result = success;
                response.Success = success;
                response.StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status404NotFound;
                response.Message = success ? "Organization deleted successfully." : "Organization not found.";
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error occurred: {ex.Message}";
            }
            return response;
        }
    }
}
