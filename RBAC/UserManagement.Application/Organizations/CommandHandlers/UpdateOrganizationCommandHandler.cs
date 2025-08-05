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
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, ResponseEntity<bool>>
    {
        private readonly IOrganizationRepository _repository;

        public UpdateOrganizationCommandHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<bool>();

            try
            {
                var entity = new Organization
                {
                    ExtId = request.ExtId,
                    Name = request.Name,
                    Code = request.Code,
                    Domain = request.Domain,
                    Status = request.Status,
                    SubscriptionPlan = request.SubscriptionPlan,
                    MaxUsers = request.MaxUsers,
                    Settings = request.Settings,
                    CreatedAt = request.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _repository.UpdateOrganizationAsync(entity);

                response.Result = result;
                response.Success = result;
                response.StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound;
                response.Message = result ? "Organization updated successfully." : "Organization not found.";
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
