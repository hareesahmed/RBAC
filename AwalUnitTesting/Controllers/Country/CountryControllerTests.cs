using Core.API.Controllers;
using Core.Application.Countries.Command;
using Core.Application.Countries.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Countries
{
    public class CountryControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly CountryController _controller;

        public CountryControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new CountryController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnStatusCodeAndResult()
        {
            // Arrange
            var response = new ResponseEntity<IEnumerable<Country>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Country> { new Country { ExtId = Guid.NewGuid(), CurrencyCode = "IN" } }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllCountryQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCountry();

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetById_ShouldSendQueryAndReturnResult()
        {
            var countryId = Guid.NewGuid();
            var response = new ResponseEntity<Country>
            {
                StatusCode = 200,
                Success = true,
                Result = new Country { ExtId = countryId, CurrencyCode = "IN" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetCountryByExtIdQuery>(q => q.extId == countryId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetCountryByExtId(countryId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Create_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateCountryCommand { CurrencyCode = "$" };
            var response = new ResponseEntity<Guid>
            {
                StatusCode = 201,
                Success = true,
                Result = Guid.NewGuid()
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateCountry(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Update_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdateCountryCommand { CurrencyCode = "$" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateCountryByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Delete_ShouldSendCommandAndReturnResult()
        {
            var countryId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteCountryCommand>(c => c.ExtId == countryId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteCountryByExtId(countryId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}
