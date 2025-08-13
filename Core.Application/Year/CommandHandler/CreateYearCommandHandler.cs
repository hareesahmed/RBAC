using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Years.CommandHandler
{
    public class CreateYearCommandHandler : IRequestHandler<CreateYearCommand, ResponseEntity<Guid>>
    {
        private readonly IYearRepository _yearRepository;
        public CreateYearCommandHandler(IYearRepository yearRepository) => _yearRepository = yearRepository;

        public async Task<ResponseEntity<Guid>> Handle(CreateYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var createYear = new Year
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
                var result = await _yearRepository.CreateYearAsync(createYear);
                return new ResponseEntity<Guid>
                {
                    Result = result,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Year created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating Year: {ex.Message}"
                };
            }
        }
    }
}
