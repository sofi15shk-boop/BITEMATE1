using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Ingredients
    {
        public int IngredientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Calories { get; set; }
        public bool IsApproved { get; set; } = false;
        public bool IsVegan { get; set; }
        public bool IsVegetarian { get; set; }
        public double Protein { get; set; }
        public bool HasSesame { get; set; }
        public double? Sugar { get; set; }
        public double? Sodium { get; set; }
        public double? SaturatedFat { get; set; }

        public string Allergies { get; set; } = string.Empty;
    }
}
