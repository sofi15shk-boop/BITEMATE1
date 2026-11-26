using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    using System;

    namespace BiteMate.Models
    {
        public class User_Households
        {
            // מזהה רשומת קשר (Primary Key)
            public int UserHouseholdId { get; set; }

            // מזהה המשתמש (Foreign Key)
            public int UserId { get; set; }

            // מזהה משק הבית (Foreign Key)
            public int HouseholdId { get; set; }

            // האם זה משק הבית המוצג כעת (פעיל)
            public bool IsActive { get; set; }

            // תאריך הצטרפות למשק הבית
            public DateTime JoinedAt { get; set; } = DateTime.Now;

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            public virtual Users User { get; set; } = null!;
            public virtual HouseHolds HouseHold { get; set; } = null!;
        }
    }
}
