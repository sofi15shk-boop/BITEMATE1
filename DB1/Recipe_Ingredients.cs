using System;
using System.Collections.Generic;
using System.Text;

namespace DB1
{
    namespace BiteMate.Models
    {
        public class Recipe_Ingredients
        {
            // מזהה רשומת קשר (Primary Key)
            public int RecipeIngredientId { get; set; }

            // מזהה המתכון (Foreign Key)
            public int RecipeId { get; set; }

            // מזהה המצרך (Foreign Key)
            public int IngredientId { get; set; }

            // כמות נדרשת מהמצרך למתכון זה
            public float AmountRequired { get; set; }

            // ==========================================
            // קשרי גומלין (Navigation Properties)
            // ==========================================

            public virtual Recipes Recipe { get; set; } = null!;
            public virtual Ingredients Ingredient { get; set; } = null!;
        }
    }
}
