using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{

    public class Users
    {
        public const string SystemAdmin = "SystemAdmin";
        public const string HouseholdAdmin = "HouseholdAdmin";
        public const string RegularUser = "RegularUser";

        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = RegularUser;
        public string FriendCode { get; set; } = string.Empty;
        public string? Preferences { get; set; } = string.Empty;
        public string? DietaryRestrictions { get; set; } = string.Empty;

        // שדה חדש לניהול סטטוס חסימה
        public bool IsBlocked { get; set; }

        public bool IsSystemAdmin => Role == SystemAdmin;
        public bool IsHouseholdAdmin => Role == HouseholdAdmin;
        public bool IsRegularUser => Role == RegularUser;
    }
}
