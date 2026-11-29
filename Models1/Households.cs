using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Households
    {
        public int HouseholdId { get; set; }
        public string HouseholdName { get; set; } = string.Empty;
        public string JoinCode { get; set; } = string.Empty;
        public int AdminUserId { get; set; }
    }
}
