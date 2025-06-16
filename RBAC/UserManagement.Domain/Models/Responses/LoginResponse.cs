using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Responses
{
    public class LoginResponse
    {
        
            public string? Token { get; set; }                 // JWT token, if login is successful
            public string? UserName { get; set; }                  // Role used for token generation
            public string Role { get; set; }    // True if user has multiple roles and no selection made
            public Guid UserId { get; set; }  // Sent if role selection is needed
        
    }
}
