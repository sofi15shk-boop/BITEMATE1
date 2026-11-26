using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    namespace BiteMate.Models
    {
        public class HouseHolds
        {
            // מזהה ייחודי למשק הבית (Primary Key)
            public int HouseholdId { get; set; }

            // שם משק הבית (לדוגמה: "דירת שותפים אלנבי")
            public string HouseholdName { get; set; } = string.Empty;

            // קוד הצטרפות קצר לבני הבית
            public string JoinCode { get; set; } = string.Empty;

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            // רשימת המשתמשים המשויכים למשק בית זה
            public virtual ICollection<User_Households> User_Households { get; set; } = new List<User_Households>();

            // רשימת המלאי והמצרכים של משק בית זה
            public virtual ICollection<Household_Inventory> Household_Inventories { get; set; } = new List<Household_Inventory>();
        }
    }
}
