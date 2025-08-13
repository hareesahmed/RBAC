using Core.API.Controllers;
using Core.Application.Discount.Commands;
using Core.Application.Discount.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Discount
{
    public class DiscountControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly DiscountController _controller;

        public DiscountControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new DiscountController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetDiscountById_ReturnsExpectedResult()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var response = new ResponseEntity<Discounts>
            {
                StatusCode = 200,
                Success = true,
                Result = new Discounts { ExtId = extId, DiscountAmount = 100 }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetDiscountByExtIdQuery>(q => q.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetDiscountByExtId(extId) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(response, result.Value);
        }

        [Fact]
        public async Task GetAllDiscounts_ReturnsExpectedResult()
        {
            // Arrange
            var response = new ResponseEntity<IEnumerable<Discounts>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Discounts> { new Discounts { ExtId = Guid.NewGuid(), DiscountAmount = 100 } }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllDiscountsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllDiscount() as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(response, result.Value);
        }

        [Fact]
        public async Task CreateDiscount_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateDiscountCommand { DiscountAmount = 100 };
            var response = new ResponseEntity<int>
            {
                StatusCode = 201,
                Success = true,
                Result = 1
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateDiscount(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task UpdateDiscount_ReturnsExpectedResult()
        {
            // Arrange
            var command = new UpdateDiscountCommand();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.UpdateDiscountByExtId(command) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(response, result.Value);
        }
        [Fact]
        public async Task DeleteDiscount_ReturnsExpectedResult()
        {
            // Arrange
            var extId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 204, 
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteDiscountCommand>(c => c.ExtId == extId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.DeleteDiscountByExtId(extId) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
            Assert.Equal(response, result.Value);
        }
    }
}
