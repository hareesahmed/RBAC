using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class CreateNavigationMenuCommandHandler
        : IRequestHandler<CreateNavigationMenuCommand, ResponseEntity<Guid>>
    {
        private readonly INavigationMenuRepository _repository;

        public CreateNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new NavigationMenu
                {
                    ExtId = Guid.NewGuid(),
                    OrganizationId = request.OrganizationId,
                    Name = request.Name,
                    Code = request.Code,
                    Description = request.Description,
                    MenuType = request.MenuType,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                var result = await _repository.CreateAsync(entity);
                return new ResponseEntity<Guid>
                {
                    Result = result,
                    Success = true,
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Navigation menu created successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error creating navigation menu: {ex.Message}"
                };
            }
        }
    }
}
