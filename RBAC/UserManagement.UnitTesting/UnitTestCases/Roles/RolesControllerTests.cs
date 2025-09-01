using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class RolesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UsersController>> _loggerMock;
        private readonly RoleController _controller;

        public RolesControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UsersController>>();
            _controller = new RoleController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllRole_ReturnsOkResult()
        {
            var roles = new List<Role>
            {
                new Role
                {
                    OrganizationId = 1,
                    Name = "Admin",
                    Code = "ADMIN",
                    RoleType = "system",
                    IsActive = true,
                    IsSystemRole = true
                }
            };

            var response = new ResponseEntity<IEnumerable<Role>>
            {
                Result = roles,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllRoleQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetAllRole();

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetRoleByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var role = new Role
            {
                OrganizationId = 1,
                Name = "User",
                Code = "USER",
                RoleType = "custom",
                IsActive = true
            };

            var response = new ResponseEntity<Role?>
            {
                Result = role,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetRoleByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetRoleByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateRole_ReturnsCreatedResult()
        {
            var command = new CreateRoleCommand
            {
                OrganizationId = 1,
                Name = "Manager",
                Code = "MANAGER",
                RoleType = "department"
            };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.CreateRole(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleByExtId_ReturnsOkResult()
        {
            var command = new UpdateRoleCommand
            {
                ExtId = Guid.NewGuid(),
                OrganizationId = 1,
                Name = "Updated Role",
                Code = "UPDATED",
                RoleType = "project"
            };

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.UpdateRoleByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteRoleByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteRoleCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.DeleteRoleByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
