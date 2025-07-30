using Core.API.Controllers;
using Core.Application.Vendor.Commands;
using Core.Application.Vendor.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class VendorControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly VendorController _controller;

    public VendorControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new VendorController(_mediatorMock.Object);
    }

    //[Fact]
    //public async Task GetAllVendors_ReturnsOkResult()
    //{
    //    // Arrange
    //    var response = new ResponseEntity<IEnumerable<VendorDto>> { StatusCode = 200, Success = true };
    //    _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllVendorQuery>(), It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(response);

    //    // Act
    //    var result = await _controller.GetAllVendors();

    //    // Assert
    //    var objectResult = Assert.IsType<ObjectResult>(result);
    //    Assert.Equal(200, objectResult.StatusCode);
    //    Assert.Equal(response, objectResult.Value);
    //}

    //[Fact]
    //public async Task GetByIdVendors_ReturnsNotFound_WhenVendorNotExists()
    //{
    //    var response = new ResponseEntity<Guid> { StatusCode = 404, Success = false };
    //    _mediatorMock.Setup(m => m.Send(It.IsAny<GetByIdVendorQuery>(), It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(response);

    //    var result = await _controller.GetByIdVendors(Guid.NewGuid());

    //    var objectResult = Assert.IsType<ObjectResult>(result);
    //    Assert.Equal(404, objectResult.StatusCode);
    //    Assert.Equal(response, objectResult.Value);
    //}

    [Fact]
    public async Task CreateVendor_ReturnsCreatedResult()
    {
        var response = new ResponseEntity<Guid> { StatusCode = 201, Success = true };
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateVendorCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.CreateVendor(new CreateVendorCommand());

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

        var result = await _controller.UpdateVendor(command);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);
        Assert.Equal(response, objectResult.Value);
    }

    [Fact]
    public async Task PatchVendor_ReturnsOkResult()
    {
        var response = new ResponseEntity<bool> { StatusCode = 200, Success = true };
        var command = new PatchVendorCommand();
        _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.PatchVendor(command);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);
        Assert.Equal(response, objectResult.Value);
    }

    [Fact]
    public async Task DeleteVendor_ReturnsNoContent_WhenSuccess()
    {
        var response = new ResponseEntity<bool> { StatusCode = 204, Success = true };
        _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteVendorCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.DeleteVendor(Guid.NewGuid());

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(204, objectResult.StatusCode);
        Assert.Equal(response, objectResult.Value);
    }
}