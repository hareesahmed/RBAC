using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using Xunit;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class MicroservicesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<MicroserviceController>> _loggerMock;
        private readonly MicroserviceController _controller;

        public MicroservicesControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<MicroserviceController>>();
            _controller = new MicroserviceController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllMicroservices_ReturnsOkResult()
        {
            var response = new ResponseEntity<List<Microservice>>
            {
                Result = new List<Microservice>
                {
                    new Microservice
                    {
                        Name = "User Service",
                        Code = "USER_SVC",
                        Description = "Handles user operations",
                        BaseUrl = "https://users.example.com",
                        Version = "v1.0.0",
                        HealthCheckEndpoint = "/health",
                        DocumentationUrl = "https://docs.example.com/user",
                        IsActive = true
                    }
                },
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Success"
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllMicroservicesQuery>(), default))
                .ReturnsAsync(response);
            var result = await _controller.GetAllMicroservices();

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetMicroserviceByExtId_ReturnsMicroservice()
        {
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<Microservice>
            {
                Result = new Microservice { Name = "User Service", Code = "USER_SVC" },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetMicroserviceByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.GetMicroserviceByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateMicroservice_ReturnsNewGuid()
        {
            var command = new CreateMicroserviceCommand
            {
                Name = "User Service",
                Code = "USER_SVC",
                Description = "Handles user operations",
                BaseUrl = "https://users.example.com",
                Version = "v1.0.0",
                HealthCheckEndpoint = "/health",
                DocumentationUrl = "https://docs.example.com/user",
                IsActive = true
            };

            var expectedResponse = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.CreateMicroservice(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateMicroserviceByExtId_ReturnsTrue()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateMicroserviceCommand
            {
                ExtId = extId,
                Name = "Updated Service",
                Code = "UPD_SVC",
                IsActive = false
            };

            var expectedResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.UpdateMicroserviceByExtId(extId, command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteMicroserviceByExtId_ReturnsTrue()
        {
            var extId = Guid.NewGuid();

            var expectedResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteMicroserviceCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.DeleteMicroserviceByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
