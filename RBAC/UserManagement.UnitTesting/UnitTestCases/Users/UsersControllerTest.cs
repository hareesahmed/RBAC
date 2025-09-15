using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.API.Controllers;
using UserManagement.Application.Users.Commands;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.UnitTesting.UnitTestCases.Users
{
    public class UsersControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UsersController>> _loggerMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UsersController>>();
            _controller = new UsersController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetUsers_ReturnsOkResult()
        {
            var users = new List<User>
             {
                    new User
                    {
                        Username = "JohnDoe",
                        Email = "john@example.com",
                        PasswordHash = "john.doe",
                        FirstName = "John",
                        LastName = "Doe"
                    }
                };
            var response = new ResponseEntity<IEnumerable<User>>
            {
                Result = users,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Success"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllUsersQuery>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(response);

            var result = await _controller.GetUsers();

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetUserByExtId_ReturnsOkResult()
        {
            var user = new User
            {
                Username = "JaneDoe",
                Email = "jane@example.com",
                PasswordHash = "secure.hash",
                FirstName = "Jane",
                LastName = "Doe"
            };
            var response = new ResponseEntity<User>
            {
                Result = user,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Found"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUsersByExtIdQuery>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(response);

            var result = await _controller.GetUserByExtId(Guid.NewGuid());

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task CreateUsers_ReturnsCreatedResult()
        {
            var response = new ResponseEntity<Guid>
            {
                Result = Guid.NewGuid(),
                Success = true,
                StatusCode = StatusCodes.Status201Created,
                Message = "Created"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateUsersCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(response);

            var command = new CreateUsersCommand
            {
                Username = "NewUser",
                Email = "new@example.com",
                PasswordHash = "hashedpassword123", 
                FirstName = "John",                 
                LastName = "Doe"     
                                                   
            };

            var result = await _controller.CreateUsers(command);

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, okResult.StatusCode);
        }


        [Fact]
        public async Task UpdateUserByExtId_ReturnsOkResult()
        {
            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Updated"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateUsersCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(response);

            var command = new UpdateUsersCommand { Username = "UpdatedUser", Email = "updated@example.com" };

            var result = await _controller.UpdateUserByExtId(Guid.NewGuid(), command);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ((ResponseEntity<bool>)okResult.Value).StatusCode);
        }

        [Fact]
        public async Task DeleteUserByExtId_ReturnsOkResult()
        {
            var response = new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Deleted"
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteUserCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(response);

            var result = await _controller.DeleteUserByExtId(Guid.NewGuid());

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ((ResponseEntity<bool>)okResult.Value).StatusCode);
        }

    }
 }
