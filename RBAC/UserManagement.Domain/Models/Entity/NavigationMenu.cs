using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class NavigationMenu : AuditableEntity
    {
        public Guid ExtId { get; set; }
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public string Name { get; set; }

        public string Code { get; set; }

        public string? Description { get; set; }

        public string MenuType { get; set; } = "main";

        public bool IsActive { get; set; } = true;
    }
}

