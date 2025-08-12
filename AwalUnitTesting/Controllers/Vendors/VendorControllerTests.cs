using Core.API.Controllers;
using Core.Application.Vendor.Commands;
using Core.Application.Vendor.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Vendor
{
    public class VendorControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly VendorController _controller;

        public VendorControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new VendorController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAllVendors_ReturnsOkResult()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<IEnumerable<Vendors>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Vendors>
                {
                    new Vendors
                    {
                        ExtId = Guid.NewGuid(),
                        VendorName = "Test Vendor",
                        VendorType = "V001",
                        IsActive = true
                    }
                },
                Message = "Vendors retrieved successfully"
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllVendorQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetAllVendors();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }

        [Fact]
        public async Task GetByIdVendors_ReturnsOkResult()
        {
            // Arrange
            var expectedResponse = new ResponseEntity<Vendors>
            {
                StatusCode = 200,
                Success = true,
                Result = new Vendors
                {
                    ExtId = Guid.NewGuid(),
                    VendorName = "Test Vendor",
                    VendorType = "V001",
                    IsActive = true
                },
                Message = "Vendor retrieved successfully"
            };

            var vendorId = Guid.NewGuid();

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetVendorByExtIdQuery>(q => q.ExtId == vendorId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetVendorsByExtId(vendorId);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(expectedResponse, objectResult.Value);
        }
        [Fact]
        public async Task CreateVendor_ReturnsCreatedResult()
        {
            var response = new ResponseEntity<Guid> { StatusCode = 201, Success = true };
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateVendorCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateVendors(new CreateVendorCommand());

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            Assert.Equal(response, objectResult.Value);

            _mediatorMock.Verify(m => m.Send(It.IsAny<CreateVendorCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateVendor_ReturnsOkResult()
        {
            var response = new ResponseEntity<bool> { StatusCode = 200, Success = true };
            var command = new UpdateVendorCommand();
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateVendorsByExtId(command);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            Assert.Equal(response, objectResult.Value);
        }

        //[Fact]
        //public async Task PatchVendor_ReturnsOkResult()
        //{
        //    var response = new ResponseEntity<bool> { StatusCode = 200, Success = true };
        //    var command = new PatchVendorCommand();
        //    _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
        //        .ReturnsAsync(response);

        //    var result = await _controller.PatchVendor(command);

        //    var objectResult = Assert.IsType<ObjectResult>(result);
        //    Assert.Equal(200, objectResult.StatusCode);
        //    Assert.Equal(response, objectResult.Value);
        //}

        [Fact]
        public async Task DeleteVendor_ReturnsNoContent_WhenSuccess()
        {
            var response = new ResponseEntity<bool> { StatusCode = 204, Success = true };
            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteVendorCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteVendorsByExtId(Guid.NewGuid());

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(204, objectResult.StatusCode);
            Assert.Equal(response, objectResult.Value);
        }
    }
}