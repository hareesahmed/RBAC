using Core.API.Controllers;
using Core.Application.ShipmentMode.Commands;
using Core.Application.ShipmentMode.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.ShipmentMode
{
    public class ShipmentModeControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly ShipmentModeController _controller;

        public ShipmentModeControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new ShipmentModeController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAllShipment_ReturnsExpectedResult()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<IEnumerable<ShipmentModes>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<ShipmentModes>
                {
                    new ShipmentModes { ExtId = Guid.NewGuid(), ShipmentModeId = 1 }
                }
            };
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllShipmentModesQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetAllShipmentMode() as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(expectedResponse, result.Value);
        }

        [Fact]
        public async Task GetByIdShipment_ReturnsExpectedResult()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<ShipmentModes>
            {
                StatusCode = 200,
                Success = true,
                Result = new ShipmentModes
                {
                    ExtId = Guid.NewGuid(),
                    ModeName = "Shipment by Id",
                    IsActive = true
                }
            };
            _mediatorMock
                .Setup(m => m.Send(It.Is<GetShipmentModeByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetShipmentModeByExtId(extId) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(expectedResponse, result.Value);
        }

        [Fact]
        public async Task Create_ReturnsExpectedResult()
        {
            // Arrange
            var command = new CreateShipmentModeCommand();
            var expectedResponse = new ResponseEntity<int>
            {
                StatusCode = 201,
                Success = true,
                Result = 1
            };
            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateShipmentMode(command) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(201, result.StatusCode);
            Assert.Equal(expectedResponse, result.Value);
        }

        [Fact]
        public async Task Update_ReturnsExpectedResult()
        {
            // Arrange
            var command = new UpdateShipmentModeCommand();
            var expectedResponse = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };
            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateShipmentModeByExtId(command) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(expectedResponse, result.Value);
        }

        [Fact]
        public async Task Delete_ReturnsExpectedResult()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var expectedResponse = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };
            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteShipmentModeCommand>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.DeleteShipmentModeByExtId(extId) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(expectedResponse, result.Value);
        }
    }
}
