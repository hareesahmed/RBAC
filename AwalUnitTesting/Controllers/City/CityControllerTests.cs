using Core.API.Controllers;
using Core.Application.Cities.Command;
using Core.Application.Cities.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Cities
{
    public class CityControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly CityController _controller;

        public CityControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new CityController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAllCity_ShouldReturnStatusCodeAndResult()
        {
            // Arrange
            var response = new ResponseEntity<IEnumerable<City>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<City> { new City { ExtId = Guid.NewGuid(), AdditionalCity1 = "TestCity" } }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllCitiesQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCity();

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetCityByExtId_ShouldSendQueryAndReturnResult()
        {
            var cityId = Guid.NewGuid();
            var response = new ResponseEntity<City>
            {
                StatusCode = 200,
                Success = true,
                Result = new City { ExtId = cityId, AdditionalCity1 = "City1" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetCityByExtIdQuery>(q => q.extId == cityId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetCityByExtId(cityId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task CreateCity_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateCityCommand { AdditionalCity1 = "NewCity" };
            var response = new ResponseEntity<Guid>
            {
                StatusCode = 201,
                Success = true,
                Result = Guid.NewGuid()
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateCity(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task UpdateCity_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdateCityCommand { AdditionalCity1 = "UpdatedCity" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateCityByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task DeleteCity_ShouldSendCommandAndReturnResult()
        {
            var cityId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteCityCommand>(c => c.ExtId == cityId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteCityByExtId(cityId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}
