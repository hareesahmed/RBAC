using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using Xunit;

namespace UserManagement.UnitTests.Controllers
{
    public class NavigationMenusControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly NavigationMenusController _controller;

        public NavigationMenusControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            var loggerMock = new Mock<ILogger<NavigationMenusController>>();
            _controller = new NavigationMenusController(_mediatorMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task GetAllNavigationMenus_ReturnsOk()
        {
            var response = new ResponseEntity<IEnumerable<NavigationMenu>>
            {
                Result = new List<NavigationMenu>(),
                Success = true,
                StatusCode = StatusCodes.Status200OK
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllNavigationMenusQuery>(), default))
                         .ReturnsAsync(response);

            var result = await _controller.GetAllNavigationMenus();

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task GetNavigationMenuByExtId_ReturnsNavigationMenu()
        {
            var extId = Guid.NewGuid();
            var response = new ResponseEntity<NavigationMenu>
            {
                Result = new NavigationMenu
                {
                    ExtId = extId,
                    Id = 1,
                    OrganizationId = 100,
                    Name = "Admin",
                    Code = "ADMIN",
                    Description = "Admin Panel",
                    MenuType = "main",
                    IsActive = true
                },
                Success = true,
                StatusCode = StatusCodes.Status200OK
            };

            _mediatorMock.Setup(m => m.Send(It.Is<GetNavigationMenuByExtIdQuery>(q => q.ExtId == extId), default))
                         .ReturnsAsync(response);

            var result = await _controller.GetNavigationMenuByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task CreateNavigationMenu_ReturnsCreatedGuid()
        {
            var command = new CreateNavigationMenuCommand
            {
                OrganizationId = 100,
                Name = "Admin",
                Code = "ADMIN",
                Description = "Admin Menu",
                MenuType = "main"
            };

            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                Success = true,
                StatusCode = StatusCodes.Status201Created,
            };

            _mediatorMock.Setup(m => m.Send(command, default))
                         .ReturnsAsync(response);

            var result = await _controller.CreateNavigationMenu(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, actionResult.StatusCode);
        }

        [Fact]
        public async Task UpdateNavigationMenuByExtId_ReturnsTrue()
        {
            var extId = Guid.NewGuid();
            var command = new UpdateNavigationMenuCommand
            {
                ExtId = extId,
                Name = "Updated Menu",
                Code = "UPDATED",
                Description = "Updated Description",
                MenuType = "main"
            };

            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK
            };

            _mediatorMock.Setup(m => m.Send(command, default))
                         .ReturnsAsync(response);

            var result = await _controller.UpdateNavigationMenuByExtId(extId, command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }

        [Fact]
        public async Task DeleteNavigationMenuByExtId_ReturnsTrue()
        {
            var extId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK
            };

            _mediatorMock.Setup(m => m.Send(It.Is<DeleteNavigationMenuCommand>(cmd => cmd.ExtId == extId), default))
                         .ReturnsAsync(response);

            var result = await _controller.DeleteNavigationMenuByExtId(extId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
        }
    }
}
