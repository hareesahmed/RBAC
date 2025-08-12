using Core.API.Controllers;
using Core.Application.Currencies.Command;
using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Currencies
{
    public class CurrencyControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly CurrencyController _controller;

        public CurrencyControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new CurrencyController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnStatusCodeAndResult()
        {
            // Arrange
            var response = new ResponseEntity<IEnumerable<Currency>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Currency>
                {
                    new Currency { ExtId = Guid.NewGuid(), CurrencyName = "USD" }
                }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllCurrencyQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCurrency();

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetById_ShouldSendQueryAndReturnResult()
        {
            var currencyId = Guid.NewGuid();
            var response = new ResponseEntity<Currency>
            {
                StatusCode = 200,
                Success = true,
                Result = new Currency { ExtId = currencyId, CurrencyName = "EUR" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetCurrencyByExtIdQuery>(q => q.ExtId == currencyId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetCurrencyByExtId(currencyId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Create_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateCurrencyCommand { CurrencyName = "INR" };
            var response = new ResponseEntity<Guid>
            {
                StatusCode = 201,
                Success = true,
                Result = Guid.NewGuid()
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateCurrency(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Update_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdateCurrencyCommand { CurrencyName = "GBP" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateCurrencyByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Delete_ShouldSendCommandAndReturnResult()
        {
            var currencyId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteCurrencyCommand>(c => c.ExtId == currencyId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteCurrencyByExtId(currencyId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}
