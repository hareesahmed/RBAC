using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases
{
    public class MenuItemsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly MenuItemsController _controller;
        private readonly Mock<ILogger<MenuItemsController>> _loggerMock;

        public MenuItemsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<MenuItemsController>>();
            _controller = new MenuItemsController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllMenuItems_ReturnsOkResult()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<IEnumerable<MenuItem>>
            {
                Result = new List<MenuItem>(),
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllMenuItemsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetAllMenuItems();

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetMenuItemByExtId_ReturnsMenuItem()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<MenuItem>
            {
                Result = new MenuItem
                {
                    ExtId = extId,
                    MenuId = 1,
                    ParentItemId = null,
                    Title = "Dashboard",
                    Icon = "dashboard_icon",
                    SortOrder = 1,
                    IsActive = true,
                    IsSeparator = false,
                    ExternalUrl = "/dashboard",
                    BadgeText = "New",
                    Metadata = "{}"
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetMenuItemByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetMenuItemByExtId(extId);

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateMenuItem_ReturnsNewGuid()
        {
            // Arrange
            var command = new CreateMenuItemCommand
            {
                MenuId = 1,
                ParentItemId = null,
                Title = "Dashboard",
                Icon = "dashboard_icon",
                SortOrder = 1,
                IsActive = true,
                IsSeparator = false,
                ExternalUrl = "/dashboard",
                BadgeText = "New",
                Metadata = "{}"
            };

            var expectedResponse = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                StatusCode = StatusCodes.Status201Created,
                Success = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateMenuItem(command);

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateMenuItemByExtId_ReturnsTrue()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var command = new UpdateMenuItemCommand
            {
                ExtId = extId,
                ParentItemId = null,
                Title = "Dashboard",
                Icon = "dashboard_icon",
                SortOrder = 1,
                IsActive = true,
                IsSeparator = false,
                ExternalUrl = "/dashboard",
                BadgeText = "New",
                Metadata = "{}"
            };

            var expectedResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateMenuItemByExtId(extId, command);

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteMenuItemByExtId_ReturnsTrue()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = 200,
                Success = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteMenuItemCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.DeleteMenuItemByExtId(extId);

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
