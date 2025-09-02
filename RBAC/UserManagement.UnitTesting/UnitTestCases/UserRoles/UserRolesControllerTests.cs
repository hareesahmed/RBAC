using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class UserRolesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UserRolesController>> _loggerMock;
        private readonly UserRolesController _controller;

        public UserRolesControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UserRolesController>>();
            _controller = new UserRolesController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetUserRoleByExtId_ReturnsOkResult()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var userRole = new UserRole
            {
                UserId = 1,
                RoleId = 2,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = 10,
                AssignmentContext = "{}"
            };

            var response = new ResponseEntity<UserRole?>
            {
                Result = userRole,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetUserRoleByExtIdQuery>(q => q.extId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            // Act
            var result = await _controller.GetUserRoleByExtId(extId);

            // Assert
            var actionResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateUserRole_ReturnsCreatedResult()
        {
            // Arrange
            var command = new CreateUserRoleCommand
            {
                UserId = 1,
                RoleId = 2,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = 10,
                AssignmentContext = "{}"
            };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            // Act
            var result = await _controller.CreateUserRole(command);

            // Assert
            var actionResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteUserRoleByExtId_ReturnsOkResult()
        {
            // Arrange
            var extId = Guid.NewGuid();

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteUserRoleCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            // Act
            var result = await _controller.DeleteUserRoleByExtId(extId);

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
