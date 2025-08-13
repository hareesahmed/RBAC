using Core.API.Controllers;
using Core.Application.PriceType.Commands;
using Core.Application.PriceType.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.PriceType
{
    public class PriceTypeControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly PriceTypeController _controller;

        public PriceTypeControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new PriceTypeController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetByIdPriceType_ShouldReturnStatusCodeAndResult()
        {
            var priceTypeId = Guid.NewGuid();
            var response = new ResponseEntity<PriceTypes>
            {
                StatusCode = 200,
                Success = true,
                Result = new PriceTypes { ExtId = priceTypeId, ProductOrItem = "Test PriceType" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetPriceTypeByExtIdQuery>(q => q.ExtId == priceTypeId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetPriceTypeByExtId(priceTypeId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetAllPriceType_ShouldReturnStatusCodeAndResult()
        {
            var response = new ResponseEntity<IEnumerable<PriceTypes>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<PriceTypes>
                {
                    new PriceTypes { ExtId = Guid.NewGuid(), ProductOrItem = "PriceType 1" }
                }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllPriceTypeQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetAllPriceType();

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task CreatePriceType_ShouldSendCommandAndReturnResult()
        {
            var command = new CreatePriceTypeCommand { ProductOrItem = "New PriceType" };
            var response = new ResponseEntity<int>
            {
                StatusCode = 201,
                Success = true,
                Result = 1
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreatePriceType(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task UpdatePriceType_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdatePriceTypeCommand { ProductOrItem = "Updated PriceType" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdatePriceTypeByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task DeletePriceType_ShouldSendCommandAndReturnResult()
        {
            var priceTypeId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeletePriceTypeCommand>(c => c.ExtId == priceTypeId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeletePriceTypeByExtId(priceTypeId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}
