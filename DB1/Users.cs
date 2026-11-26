using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    namespace BiteMate.Models
    {
        public class Users
        {
            public int UserId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = "HouseholdUser";
            public string FriendCode { get; set; } = string.Empty;

        }
    }
}

