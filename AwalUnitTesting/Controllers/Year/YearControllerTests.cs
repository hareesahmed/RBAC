using Core.API.Controllers;
using Core.Application.Years.Command;
using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Years
{
    public class YearControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly YearController _controller;

        public YearControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new YearController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithYears()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<IEnumerable<Year>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Year> { new Year { Id = 1, IsCurrentYear = false } },
                Message = "Years retrieved successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllYearsQuery>(), default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetAllYear();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithYear()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<Year>
            {
                StatusCode = 200,
                Success = true,
                Result = new Year { Id = 1, IsCurrentYear = false },
                Message = "Year retrieved successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetYearByExtIdQuery>(q => q.ExtId == extId), default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetYearByExtId(extId);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task Create_ReturnsCreatedYear()
        {
            // Arrange
            var command = new CreateYearCommand { IsCurrentYear = false };
            var expectedResponse = new ResponseEntity<Guid>
            {
                StatusCode = 201,
                Success = true,
                Result = Guid.NewGuid(),
                Message = "Year created successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(command, default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateYear(command);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task Update_ReturnsOkWithTrue()
        {
            // Arrange
            var command = new UpdateYearCommand { ExtId = Guid.NewGuid(), IsCurrentYear = true };
            var expectedResponse = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true,
                Message = "Year updated successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(command, default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateYearByExtId(command);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task Delete_ReturnsOkWithTrue()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true,
                Message = "Year deleted successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteYearCommand>(c => c.ExtId == extId), default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.DeleteYearByExtId(extId);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }
    }
}
