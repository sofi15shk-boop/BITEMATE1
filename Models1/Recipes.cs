using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Recipes
    {
        public int RecipeId { get; set; }
        public int AuthorUserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string MealType { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public int PrepTimeMinutes { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public float AverageRating { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;

    }
}
