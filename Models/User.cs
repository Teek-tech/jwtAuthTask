using System;
using System.Collections.Generic;

namespace JwtAuthApiTask.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public List<RefreshToken> RefreshTokens {get; set;} = new();
    }
}