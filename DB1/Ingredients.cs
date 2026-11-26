using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    namespace BiteMate.Models
    {
        public class Ingredients
        {
            // מזהה מצרך בקטלוג (Primary Key)
            public int IngredientId { get; set; }

            // שם המצרך (למשל: עגבנייה, חלב 3%)
            public string Name { get; set; } = string.Empty;

            // קטגוריה (מוצרי חלב, ירקות, דגנים וכו')
            public string Category { get; set; } = string.Empty;

            // האם המוצר בעל תוקף קצר/מתקלקל
            public bool IsPerishable { get; set; }

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            public virtual ICollection<Household_Inventory> Household_Inventories { get; set; } = new List<Household_Inventory>();
            public virtual ICollection<Recipe_Ingredients> Recipe_Ingredients { get; set; } = new List<Recipe_Ingredients>();
        }
    }
}
