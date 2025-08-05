using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.ScreenActions.Commands
{
    public class UpdateScreenActionCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int ScreenId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public string ActionType { get; set; }
        public string? ButtonText { get; set; }
        public string? Icon { get; set; }
        public bool IsDangerous { get; set; } = false;
        public bool RequiresConfirmation { get; set; } = false;
        public int SortOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public int? UpdatedBy { get; set; }
    }

}
