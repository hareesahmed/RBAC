using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using UserManagement.API.Controllers;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Requests;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.UnitTesting.UnitTestCases.Auth
{
    public class AuthControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly AuthController _controller;
        private readonly Mock<ILogger<AuthController>> _loggerMock;

        public AuthControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<AuthController>>();
            _controller = new AuthController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Register_ReturnsExpectedStatusCodeAndResponse()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<int>
            {
                Success = true,
                StatusCode = 201,
                Message = "User registered successfully",
                Result = 1
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Register(new RegisterUserCommand());

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(expectedResponse.StatusCode, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task Login_ShouldReturnResponseEntity()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var loggerMock = new Mock<ILogger<AuthController>>(); 
            var expectedResponse = new ResponseEntity<LoginResponse>
            {
                Result = new LoginResponse { AccessToken = "abc123" },
                StatusCode = 200,
                Success = true,
                Message = "Login successful"
            };

            mediatorMock
                .Setup(m => m.Send(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var controller = new AuthController(mediatorMock.Object, loggerMock.Object);

            var command = new LoginUserCommand
            {
                UsernameOrEmail = "test",
                Password = "pass"
            };

            // Act
            var actionResult = await controller.Login(command);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var actualResponse = Assert.IsType<ResponseEntity<LoginResponse>>(okResult.Value);

            // Assert
            Assert.Equal(expectedResponse.StatusCode, actualResponse.StatusCode);
            Assert.True(actualResponse.Success);
            Assert.Equal("Login successful", actualResponse.Message);
        }
        [Fact]
        public async Task ChangePassword_ReturnsExpectedStatusCodeAndResponse()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<bool>
            {
                Success = true,
                StatusCode = 200,
                Message = "Password changed successfully",
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<ChangePasswordCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var request = new ChangePasswordRequest
            {
                CurrentPassword = "oldPass",
                NewPassword = "newPass"
            };

            // 🔑 Create fake authenticated user
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, "123")  // fake user ID
    };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };

            // Act
            var result = await _controller.ChangePassword(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            var actualResponse = Assert.IsType<ResponseEntity<bool>>(objectResult.Value);

            Assert.Equal(expectedResponse.StatusCode, actualResponse.StatusCode);
            Assert.Equal(expectedResponse.Success, actualResponse.Success);
            Assert.Equal(expectedResponse.Message, actualResponse.Message);
            Assert.Equal(expectedResponse.Result, actualResponse.Result);
        }



        [Fact]
        public async Task GetCurrentUser_ReturnsExpectedStatusCodeAndResponse()
        {
            var expectedResponse = new ResponseEntity<LoginDTO>
            {
                Success = true,
                StatusCode = 200,
                Message = "User details fetched",
                Result = new LoginDTO()
            };

            var userId = Guid.NewGuid();
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetLoginDetailsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Mock user in HttpContext
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var user = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            var result = await _controller.GetCurrentUser();

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(expectedResponse.StatusCode, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }
    }
}
