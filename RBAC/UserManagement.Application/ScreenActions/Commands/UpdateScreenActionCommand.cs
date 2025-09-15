using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.ScreenActions.Commands
{
    public class UpdateScreenActionCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int ScreenId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public  string Name { get; set; }

        [Required(ErrorMessage = "Code is required")]
        [StringLength(100, ErrorMessage = "Code cannot exceed 100 characters")]
        public  string Code { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "ActionType is required")]
        [StringLength(50, ErrorMessage = "ActionType cannot exceed 50 characters")]
        public required string ActionType { get; set; }

        [StringLength(50, ErrorMessage = "ButtonText cannot exceed 50 characters")]
        public string? ButtonText { get; set; }

        [StringLength(100, ErrorMessage = "Icon cannot exceed 100 characters")]
        public string? Icon { get; set; }

        public bool IsDangerous { get; set; } = false;

        public bool RequiresConfirmation { get; set; } = false;

        [Range(0, int.MaxValue, ErrorMessage = "SortOrder must be a non-negative number")]
        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
        public int? UpdatedBy { get; set; }
    }

}
