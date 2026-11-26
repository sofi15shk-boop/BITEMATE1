using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    namespace BiteMate.Models
    {
        public class Recipes
        {
            // מזהה מתכון ייחודי (Primary Key)
            public int RecipeId { get; set; }

            // מזהה המשתמש שיצר את המתכון (Foreign Key)
            public int AuthorUserId { get; set; }

            // שם המתכון
            public string Title { get; set; } = string.Empty;

            // סוג ארוחה (בוקר / צהריים / ערב / מתוק / מלוח)
            public string MealType { get; set; } = string.Empty;

            // רמת קושי (קל / בינוני / מורכב)
            public string Difficulty { get; set; } = string.Empty;

            // זמן הכנה בדקות
            public int PrepTimeMinutes { get; set; }

            // שלבי ההכנה המפורטים
            public string Instructions { get; set; } = string.Empty;

            // ממוצע דירוג כוכבים (1-5)
            public float AverageRating { get; set; }

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            public virtual Users AuthorUser { get; set; } = null!;
            public virtual ICollection<Recipe_Ingredients> Recipe_Ingredients { get; set; } = new List<Recipe_Ingredients>();
        }
    }
}
