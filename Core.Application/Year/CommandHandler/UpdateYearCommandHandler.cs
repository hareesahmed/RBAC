using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Years.CommandHandler
{
    public class UpdateYearCommandHandler : IRequestHandler<UpdateYearCommand, ResponseEntity<bool>>
    {
        private readonly IYearRepository _yearRepository;
        public UpdateYearCommandHandler(IYearRepository yearRepository) => _yearRepository = yearRepository;

        public async Task<ResponseEntity<bool>> Handle(UpdateYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updatedYear = new Year
                {
                    ExtId = request.ExtId,
                    YearNumber = request.YearNumber,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    YearType = request.YearType,
                    Status = request.Status,
                    IsCurrentYear = request.IsCurrentYear,
                    IsActive = true,
                    ScreenId = request.ScreenId,
                    IsDeleted = false,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };
                var success = await _yearRepository.UpdateYearByExtIdAsync(updatedYear);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                    Success = success,
                    Message = success ? "Year updated successfully" : "Failed to update"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating Year: {ex.Message}"
                };
            }
        }
    }
}
