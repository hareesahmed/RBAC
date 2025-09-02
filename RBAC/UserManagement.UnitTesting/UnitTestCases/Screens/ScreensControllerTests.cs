using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Screens.Commands;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class ScreensControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<ScreenController>> _loggerMock;
        private readonly ScreenController _controller;

        public ScreensControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<ScreenController>>();
            _controller = new ScreenController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllScreen_ReturnsOk()
        {
            var screens = new List<Screen>
            {
                new Screen { Name = "Dashboard", Code = "DASH", DisplayName = "Dashboard", MicroserviceId = 1 }
            };

            var response = new ResponseEntity<IEnumerable<Screen>>
            {
                Result = screens,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllScreenQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetAllScreen();

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetScreenByExtId_ReturnsOk()
        {
            var extId = Guid.NewGuid();
            var screen = new Screen { Name = "Profile", Code = "PROF", DisplayName = "Profile", MicroserviceId = 2 };

            var response = new ResponseEntity<Screen?>
            {
                Result = screen,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetScreenByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetScreenByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateScreen_ReturnsCreated()
        {
            var command = new CreateScreenCommand { Name = "Settings", Code = "SETTINGS", DisplayName = "Settings", MicroserviceId = 3 };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.CreateScreen(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateScreen_ReturnsOk()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateScreenCommand { ExtId = extId, Name = "Updated Screen", Code = "UPD" };

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.UpdateScreen(extId, command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteScreen_ReturnsOk()
        {
            var extId = Guid.NewGuid();

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteScreenCommand>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.DeleteScreen(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
