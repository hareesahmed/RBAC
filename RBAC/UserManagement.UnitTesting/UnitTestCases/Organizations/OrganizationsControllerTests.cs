using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class OrganizationsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<OrganizationsController>> _loggerMock;
        private readonly OrganizationsController _controller;

        public OrganizationsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<OrganizationsController>>();
            _controller = new OrganizationsController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllOrganizations_ReturnsOkResult()
        {
            var organizations = new List<Organization>
            {
                new Organization
                {
                    Name = "Test Org",
                    Code = "TEST_ORG",
                    Status = "active",
                    MaxUsers = 100,
                    Settings = "{}",
                    IsActive = true
                }
            };

            var response = new ResponseEntity<IEnumerable<Organization>>
            {
                Result = organizations,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllOrganizationsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetAllOrganizations();

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetOrganizationByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var organization = new Organization
            {
                Name = "Test Org",
                Code = "TEST_ORG",
                Status = "active",
                MaxUsers = 100,
                Settings = "{}",
                IsActive = true
            };

            var response = new ResponseEntity<Organization?>
            {
                Result = organization,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetOrganizationByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetByIdOrganizations(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateOrganization_ReturnsCreatedResult()
        {
            var command = new CreateOrganizationCommand
            {
                Name = "Test Org",
                Code = "TEST_ORG",
                Status = "active",
                MaxUsers = 100,
                Settings = "{}"
            };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.CreateOrganization(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateOrganizationByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateOrganizationCommand
            {
                ExtId = extId,
                Name = "Updated Org",
                Code = "UPDATED",
                Status = "active",
                MaxUsers = StatusCodes.Status200OK,
                Settings = "{}"
            };

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = 200,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.UpdateOrganizationByExtId(extId, command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteOrganizationByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteOrganizationCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.DeleteOrganizationByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
