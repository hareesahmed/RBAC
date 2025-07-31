using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace UserManagement.Domain.Models.Responses
{
    public class LoginDTO
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public OrganizationDto Organization { get; set; }
        public List<RoleDto> Roles { get; set; }
        public List<MicroserviceDto> Modules { get; set; } 
    }

    public class OrganizationDto
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; set; }
    }

    public class RoleDto
    {
        public Guid RoleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class MicroserviceDto
    {
        public Guid MicroServiceId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string BaseUrl { get; set; }
        public string Version { get; set; }
        public int SortOrder { get; set; }
        public string ExternalUrl { get; set; }
        public bool IsSeparator { get; set; }
        public string Type { get; set; }
        public List<string> Permissions { get; set; }
        public List<MenuItemDto> MenuItems { get; set; } 
    }

    public class MenuItemDto
    {
        public Guid MenuItemId { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public string ExternalUrl { get; set; }
        public bool IsSeparator { get; set; }
        public string Type { get; set; }
        public List<string> Permissions { get; set; }
        public List<ScreenDto> MenuItems { get; set; }
    }

    public class ScreenDto
    {
        public Guid ScreenId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string Type { get; set; }
        public string RoutePath { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsMenuItem { get; set; }
        public List<string> Permissions { get; set; }
        public List<ScreenActionDto> Actions { get; set; }
    }

    public class ScreenActionDto
    {
        public Guid ActionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ButtonText { get; set; }
        public bool IsDangerous { get; set; }
        public List<string> Permissions { get; set; }
    }
}
