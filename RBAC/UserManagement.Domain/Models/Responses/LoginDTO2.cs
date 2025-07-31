namespace UserManagement.Domain.Models.Responses
{
    public class LoginDTO2
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public OrganizationDto2 Organization { get; set; }
        public List<RoleDto2> Roles { get; set; }
        public List<MicroserviceDto2> Module { get; set; }
    }

    public class OrganizationDto2
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; set; }
    }

    public class RoleDto2
    {
        public Guid RoleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class MicroserviceDto2
    {
        public Guid ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Version { get; set; }
        public int SortOrder { get; set; }
        public string Type { get; set; }
        public List<string> Permissions { get; set; }
        public List<WrapperScreenDto2> Screen { get; set; }
    }

    public class WrapperScreenDto2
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
        public List<MenuScreenDto2> Screen { get; set; }
    }

    public class MenuScreenDto2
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
        public List<PageScreenDto2> Screen { get; set; }
    }

    public class PageScreenDto2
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
        public List<ScreenActionDto2> Actions { get; set; }
    }

    public class ScreenActionDto2
    {
        public Guid ActionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public List<string> Permissions { get; set; }
    }
}
