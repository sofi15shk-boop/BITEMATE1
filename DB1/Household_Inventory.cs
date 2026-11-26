using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    using System;

    namespace BiteMate.Models
    {
        public class Household_Inventory
        {
            // מזהה פריט במלאי (Primary Key)
            public int InventoryId { get; set; }

            // מזהה משק הבית (Foreign Key)
            public int HouseholdId { get; set; }

            // מזהה המצרך מתוך הקטלוג (Foreign Key)
            public int IngredientId { get; set; }

            // כמות במלאי
            public float Quantity { get; set; }

            // תאריך תפוגה (ניתן להגדרה כ-null אם אין תפוגה)
            public DateTime? ExpirationDate { get; set; }

            // האם המוצר נמצא ברשימת הקניות (true = ברשימה, false = במלאי)
            public bool IsInShoppingList { get; set; }

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            public virtual HouseHolds HouseHold { get; set; } = null!;
            public virtual Ingredients Ingredient { get; set; } = null!;
        }
    }
}
