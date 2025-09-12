using Core.API.Controllers;
using Core.Application.Contact.Command;
using Core.Application.Contact.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AwalUnitTesting.Controllers.Contactss
{
    public class ContactsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly ContactsController _controller;

        public ContactsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new ContactsController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnStatusCodeAndResult()
        {
            // Arrange
            var response = new ResponseEntity<IEnumerable<Contacts>>
            {
                StatusCode = 200,
                Success = true,
                Result = new List<Contacts> { new Contacts { ExtId = Guid.NewGuid(), ContactOwner = "TestContacts" } }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllContactQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllContacts();

            // Assert
            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task GetById_ShouldSendQueryAndReturnResult()
        {
            var ContactsId = Guid.NewGuid();
            var response = new ResponseEntity<Contacts>
            {
                StatusCode = 200,
                Success = true,
                Result = new Contacts { ExtId = ContactsId, ContactOwner = "Contacts1" }
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<GetContactByExtIdQuery>(q => q.extId == ContactsId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.GetContactsByExtId(ContactsId);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Create_ShouldSendCommandAndReturnResult()
        {
            var command = new CreateContactCommand { ContactOwner = "NewContacts" };
            var response = new ResponseEntity<Guid>
            {
                StatusCode = 201,
                Success = true,
                Result = Guid.NewGuid()
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.CreateContacts(command);

            var actionResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Update_ShouldSendCommandAndReturnResult()
        {
            var command = new UpdateContactCommand { ContactOwner = "UpdatedContacts" };
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.UpdateContactsByExtId(command);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }

        [Fact]
        public async Task Delete_ShouldSendCommandAndReturnResult()
        {
            var ContactsId = Guid.NewGuid();
            var response = new ResponseEntity<bool>
            {
                StatusCode = 200,
                Success = true,
                Result = true
            };

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteContactCommand>(c => c.ExtId == ContactsId), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _controller.DeleteContactsByExtId(ContactsId);

            var actionResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(200, actionResult.StatusCode);
            Assert.Equal(response, actionResult.Value);
        }
    }
}