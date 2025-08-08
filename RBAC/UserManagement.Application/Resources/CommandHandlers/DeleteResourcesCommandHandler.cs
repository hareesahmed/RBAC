using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Resources.Commands;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Resources.CommandHandlers
{
    public class DeleteResourcesCommandHandler : IRequestHandler<DeleteResourcesCommand, ResponseEntity<bool>>
    {
        private readonly IResourcesRepository _resourcesRepository;

        public DeleteResourcesCommandHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<bool>> Handle(DeleteResourcesCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _resourcesRepository.DeleteResourcesByExtIdAsync(command.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = response,
                    Success = response,
                    Message = response ? "Resource deleted successfully." : "Resource not found or already deleted.",
                    StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error deleting resource: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
