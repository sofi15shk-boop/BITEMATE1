using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Recipe_Ingredients
    {
        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public double AmountRequired { get; set; }
        public int? UnitId { get; set; }

    }
}
