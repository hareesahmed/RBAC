using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases.RolesPermissions
{
    public class RolePermissionsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UsersController>> _loggerMock;
        private readonly RolePermissionsController _controller;

        public RolePermissionsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UsersController>>();
            _controller = new RolePermissionsController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetRolePermissionByExtId_ReturnsOkResult_WithExpectedData()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<RolePermission?>
            {
                Result = new RolePermission
                {
                    RoleId = 1,
                    PermissionId = 2,
                    GrantedAt = DateTime.UtcNow,
                    GrantedBy = 10
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Success"
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetRolePermissionsByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetRolePermissionByExtId(extId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ResponseEntity<RolePermission?>>(okResult.Value);
            Assert.Equal(expectedResponse.StatusCode, response.StatusCode);
            Assert.True(response.Success);
        }

        [Fact]
        public async Task CreateRolePermissions_ReturnsStatusCode_WithExpectedResponse()
        {
            // Arrange
            var command = new CreateRolePermissionCommand
            {
                RoleId = 1,
                PermissionId = 2,
                GrantedBy = 5
            };

            var expectedResponse = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true,
                Message = "Created"
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                         .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateRolePermissions(command);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            var response = Assert.IsType<ResponseEntity<Guid>>(statusCodeResult.Value);
            Assert.Equal(expectedResponse.StatusCode, statusCodeResult.StatusCode);
            Assert.True(response.Success);
        }
    }
}
