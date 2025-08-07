using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Requests
{
    public class UserSession
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public int UserId { get; set; }
        public string SessionToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
    }
}
