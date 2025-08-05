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
    public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, ResponseEntity<Guid>>
    {
        private readonly IOrganizationRepository _repository;

        public CreateOrganizationCommandHandler(IOrganizationRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Guid>();

            try
            {
                var organization = new Organization
                {
                    ExtId = Guid.NewGuid(),
                    Name = request.Name,
                    Code = request.Code,
                    Domain = request.Domain,
                    Status = request.Status,
                    SubscriptionPlan = request.SubscriptionPlan,
                    MaxUsers = request.MaxUsers,
                    Settings = request.Settings,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var createdId = await _repository.CreateOrganizationAsync(organization);

                response.Result = createdId;
                response.Success = true;
                response.StatusCode = StatusCodes.Status201Created;
                response.Message = "Organization created successfully.";
            }
            catch (Exception ex)
            {
                response.Result = Guid.Empty;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error occurred: {ex.Message}";
            }

            return response;
        }
    }
}
