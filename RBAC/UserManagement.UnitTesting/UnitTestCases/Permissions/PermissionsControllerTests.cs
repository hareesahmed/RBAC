using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTests.Controllers
{
    public class PermissionsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<PermissionsController>> _loggerMock;
        private readonly PermissionsController _controller;

        public PermissionsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<PermissionsController>>();
            _controller = new PermissionsController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllPermissions_ReturnsOkResult()
        {
            var permissions = new List<Permission> 
            { 
                new Permission 
                { 
                    Name = "Read Users", 
                    Code = "USER.READ", 
                    Action = "READ", 
                    ResourceId = 1 
                } 
            };
            var response = new ResponseEntity<IEnumerable<Permission>>
            {
                Result = permissions,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Success"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllPermissionsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetAllPermissions();

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetPermissionByExtId_ReturnsOkResult()
        {
            var permission = new Permission { Name = "Delete User", Code = "USER.DELETE", Action = "DELETE", ResourceId = 2 };
            var response = new ResponseEntity<Permission>
            {
                Result = permission,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Found"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetByExtIdPermissionQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetPermissionByExtId(Guid.NewGuid());

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task CreatePermission_ReturnsOkResult()
        {
            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                Success = true,
                StatusCode = StatusCodes.Status201Created,
                Message = "Created"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePermissionCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var command = new CreatePermissionCommand { Name = "Create User", Code = "USER.CREATE", Action = "CREATE", ResourceId = 1 };

            var result = await _controller.CreatePermission(command);

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, okResult.StatusCode);
        }

        [Fact]
        public async Task UpdatePermissionByExtId_ReturnsOkResult()
        {
            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Updated"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePermissionCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var command = new UpdatePermissionCommand { ExtId = Guid.NewGuid(), Name = "Update Permission", Code = "PERM.UPDATE", Action = "UPDATE", ResourceId = 3 };

            var result = await _controller.UpdatePermissionByExtId(command.ExtId, command);

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task DeletePermissionByExtId_ReturnsOkResult()
        {
            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Deleted"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<DeletePermissionCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.DeletePermissionByExtId(Guid.NewGuid());

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }
    }
}
