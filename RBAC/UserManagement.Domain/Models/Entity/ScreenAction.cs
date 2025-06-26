using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Domain.Models.Entity
{
    public class ScreenAction : AuditableEntity
    {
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
        [JsonIgnore]
        public  Screen? Screen { get; set; }
    }

}
