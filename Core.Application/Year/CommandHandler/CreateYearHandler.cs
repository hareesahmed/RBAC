using Core.Application.Currencies.Command;
using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using IRepository.Currencies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Years.CommandHandler
{
    public class CreateYearHandler : IRequestHandler<CreateYearCommand, ResponseEntity<Guid>>
    {
        private readonly IYearRepository _repository;
        public CreateYearHandler(IYearRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Guid>> Handle(CreateYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Year
                {
                    ExtId = Guid.NewGuid(),
                    YearNumber = request.YearNumber,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    YearType = request.YearType,
                    Status = request.Status,
                    IsCurrentYear = request.IsCurrentYear,
                    IsActive = true,
                    ScreenId = request.ScreenId,
                    IsDeleted = false,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                var id = await _repository.CreateYearAsync(entity);
                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Year created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating Year: {ex.Message}"
                };
            }
        }
    }
}
