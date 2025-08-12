using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;

namespace Core.Application.Years.CommandHandler
{
    public class UpdateYearHandler : IRequestHandler<UpdateYearCommand, ResponseEntity<bool>>
    {
        private readonly IYearRepository _repository;
        public UpdateYearHandler(IYearRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(UpdateYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Year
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
                var success = await _repository.UpdateYearByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? 200 : 400,
                    Success = success,
                    Message = success ? "Year updated successfully" : "Failed to update"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating Year: {ex.Message}"
                };
            }
        }
    }
}
