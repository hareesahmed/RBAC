using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.Command
{
    public class RefreshTokenCommand : IRequest<ResponseEntity<RefreshTokenResponse>>
    {
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
