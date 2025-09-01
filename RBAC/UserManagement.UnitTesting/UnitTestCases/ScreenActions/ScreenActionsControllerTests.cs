using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class ScreenActionsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<ScreenActionController>> _loggerMock;
        private readonly ScreenActionController _controller;

        public ScreenActionsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<ScreenActionController>>();
            _controller = new ScreenActionController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllScreenActions_ReturnsOkResult()
        {
            var actions = new List<ScreenAction>
            {
                new ScreenAction { Name = "Save", Code = "SAVE", ActionType = "button" }
            };

            var response = new ResponseEntity<IEnumerable<ScreenAction>>
            {
                Result = actions,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllScreenActionQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetAllScreenActions();

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetScreenActionByExtId_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var screenAction = new ScreenAction { Name = "Edit", Code = "EDIT", ActionType = "icon" };

            var response = new ResponseEntity<ScreenAction?>
            {
                Result = screenAction,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetScreenActionByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.GetScreenActionByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateScreenAction_ReturnsCreatedResult()
        {
            var command = new CreateScreenActionCommand { Name = "Delete", Code = "DELETE", ActionType = "button" };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.CreateScreenAction(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateScreenAction_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateScreenActionCommand { ExtId = extId, Name = "Update", Code = "UPDATE", ActionType = "link" };

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.UpdateScreenAction(extId, command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteScreenAction_ReturnsOkResult()
        {
            var extId = Guid.NewGuid();

            var response = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteScreenActionCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>())).ReturnsAsync(response);

            var result = await _controller.DeleteScreenAction(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
