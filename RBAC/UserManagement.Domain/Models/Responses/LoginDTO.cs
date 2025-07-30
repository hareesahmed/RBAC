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
        public List<MicroserviceDto> Module { get; set; }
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
        public Guid ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Version { get; set; }
        public int SortOrder { get; set; }
        public string Type { get; set; }
        public List<string> Permissions { get; set; }
        public List<WrapperScreenDto> Screen { get; set; }
    }

    public class WrapperScreenDto
    {
        public Guid ScreenId { get; set; }
        public Guid ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string RoutePath { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsMenuItem { get; set; }
        public string Type { get; set; }
        public List<MenuScreenDto> Screen { get; set; }
    }

    public class MenuScreenDto
    {
        public Guid ScreenId { get; set; }
        public Guid ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string RoutePath { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsMenuItem { get; set; }
        public string Type { get; set; }
        public List<PageScreenDto> Screen { get; set; }
    }

    public class PageScreenDto
    {
        public Guid ScreenId { get; set; }
        public Guid ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string RoutePath { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsMenuItem { get; set; }
        public string Type { get; set; }
        public List<ScreenActionDto> Actions { get; set; }
    }

    public class ScreenActionDto
    {
        public Guid ActionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public List<string> Permissions { get; set; }
    }
}
