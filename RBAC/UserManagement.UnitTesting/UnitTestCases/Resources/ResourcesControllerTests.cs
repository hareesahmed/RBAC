using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Resources.Commands;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class ResourcesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<ResourcesController>> _loggerMock;
        private readonly ResourcesController _controller;

        public ResourcesControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<ResourcesController>>();
            _controller = new ResourcesController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllResources_ReturnsOkResult()
        {
            var mockResponse = new ResponseEntity<IEnumerable<Resource>>
            {
                Result = new List<Resource> { new Resource { Name = "Test", Code = "TEST_CODE", ResourceType = "API", Metadata = "{}" } },
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Success"
            };

            _mediatorMock.Setup(x => x.Send(It.IsAny<GetAllResourcesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(mockResponse);

            var result = await _controller.GetAllResources();

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetResourceByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var mockResponse = new ResponseEntity<Resource>
            {
                Result = new Resource { Name = "Test", Code = "TEST_CODE", ResourceType = "API", Metadata = "{}" },
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Success"
            };

            _mediatorMock.Setup(x => x.Send(It.Is<GetResourcesByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(mockResponse);

            var result = await _controller.GetResourceByExtId(extId);

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task CreateResource_ReturnsOkResult()
        {
            var command = new CreateResourcesCommand();
            var mockResponse = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true,
                Message = "Created"
            };

            _mediatorMock.Setup(x => x.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(mockResponse);

            var result = await _controller.CreateResource(command);

            var createdResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);
        }

        [Fact]
        public async Task UpdateResourceByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateResourcesCommand();
            var mockResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Updated"
            };

            _mediatorMock.Setup(x => x.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(mockResponse);

            var result = await _controller.UpdateResourceByExtId(extId, command);

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task DeleteResourceByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var mockResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Deleted"
            };

            _mediatorMock.Setup(x => x.Send(It.Is<DeleteResourcesCommand>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(mockResponse);

            var result = await _controller.DeleteResourceByExtId(extId);

            var okResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
        }
    }
}
