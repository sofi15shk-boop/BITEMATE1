using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class User_Households
    {
        public int UserId { get; set; }
        public int HouseholdId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.Now;

    }
}
