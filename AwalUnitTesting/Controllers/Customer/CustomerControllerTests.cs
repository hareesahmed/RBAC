using Core.API.Controllers;
using Core.Application.Customer.Commands;
using Core.Application.Customer.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Customer
{
    public class CustomerControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly CustomerController _controller;

        public CustomerControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new CustomerController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetCustomerById_ShouldReturnStatusCodeAndResult()
        {
            var customerId = Guid.NewGuid();
            var response = new ResponseEntity<Customers>
            {
                StatusCode = 200,
                Success = true,
                Result = new Customers { ExtId = customerId, CustomerCode = "Test Customer" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetCustomerByExtIdQuery>(q => q.ExtId == customerId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetCustomerByExtId(customerId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetAllCustomers_ShouldReturnStatusCodeAndResult()
        {
            var response = new ResponseEntity<IEnumerable<Customers>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Customers> { new Customers { ExtId = Guid.NewGuid(), CustomerCode = "Customer 1" } }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllCustomersQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetAllCustomer();

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task CreateCustomer_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateCustomerCommand { CustomerCode = "New Customer" };
            var response = new ResponseEntity<int>
            {
                StatusCode = 201,
                Success = true,
                Result = 1
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateCustomer(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task UpdateCustomer_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdateCustomerCommand { CustomerCode = "Updated Customer" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateCustomerByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task DeleteCustomer_ShouldSendCommandAndReturnResult()
        {
            var customerId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteCustomerCommand>(c => c.ExtId == customerId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteCustomerByExtId(customerId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}
