using MediatR;
using Sales.Application.PriceRange.Command;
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
    public class UpdatePriceRangeCommandHandler : IRequestHandler<UpdatePriceRangeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceRangeRepository _repository;

        public UpdatePriceRangeCommandHandler(IPriceRangeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdatePriceRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new PriceRanges
                {
                    PriceRangeId = request.PriceRangeId,
                    CompanyId = request.CompanyId,
                    PriceRangeValue = request.PriceRangeValue,
                    CurrencyId = request.CurrencyId,
                    ValidFrom = request.ValidFrom,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var result = await _repository.UpdateAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Price range updated successfully" : "Price range not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating price range: {ex.Message}"
                };
            }
        }
    }
}
