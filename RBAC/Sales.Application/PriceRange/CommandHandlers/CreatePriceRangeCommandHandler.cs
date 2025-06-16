using MediatR;
using Sales.Application.BusinessTypes.Command;
using Sales.Application.PriceRange.Command;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.IRepository.PriceRange;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.PriceRange.CommandHandlers
{
    public class CreatePriceRangeCommandHandler: IRequestHandler<CreatePriceRangeCommand, ResponseEntity<int>>
    {
        private readonly IPriceRangeRepository _repository;

        public CreatePriceRangeCommandHandler(IPriceRangeRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<int>> Handle(CreatePriceRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new PriceRanges
                {
                    PriceRangeValue = request.PriceRangeValue,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    CreationDate = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var id = await _repository.CreateAsync(entity);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Price Range created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating business type: {ex.Message}"
                };
            }
        }

    }
}
