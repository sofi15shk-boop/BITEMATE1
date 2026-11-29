using Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBL
{
    public class RecipesDB : BaseDB<Recipes>
    {
        protected override string GetTableName() => "RECIPES";
        protected override string GetPrimaryKeyName() => "recipeId";

        protected override async Task<Recipes> CreateModelAsync(object[] row)
        {
            Recipes r = new Recipes();
            r.RecipeId = int.Parse(row[0].ToString());
            r.AuthorUserId = int.Parse(row[1].ToString());
            r.Title = row[2]?.ToString() ?? string.Empty;
            r.MealType = row[3]?.ToString() ?? string.Empty;
            r.Difficulty = row[4]?.ToString() ?? string.Empty;
            r.PrepTimeMinutes = int.Parse(row[5].ToString());
            r.Instructions = row[6]?.ToString() ?? string.Empty;
            r.AverageRating = float.Parse(row[7].ToString());
            r.ImageUrl = row.Length > 8 && row[8] != null && row[8] != DBNull.Value ? row[8].ToString() : string.Empty;
            r.IsApproved = row.Length > 9 && row[9] != null && row[9] != DBNull.Value
                ? Convert.ToBoolean(row[9])
                : true;
            return r;
        }

        public async Task<List<Recipes>> GetAllAsync()
        {
            return (List<Recipes>)await SelectAllAsync();
        }

        public async Task<Recipes> InsertGetObjAsync(Recipes recipe)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "authorUserId", recipe.AuthorUserId },
                { "title", recipe.Title },
                { "mealType", recipe.MealType },
                { "difficulty", recipe.Difficulty },
                { "prepTimeMinutes", recipe.PrepTimeMinutes },
                { "instructions", recipe.Instructions },
                { "averageRating", recipe.AverageRating },
                { "imageUrl", recipe.ImageUrl ?? string.Empty },
                { "is_approved", recipe.IsApproved ? 1 : 0 }
            };
            return (Recipes)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Recipes recipe)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "authorUserId", recipe.AuthorUserId },
                { "title", recipe.Title },
                { "mealType", recipe.MealType },
                { "difficulty", recipe.Difficulty },
                { "prepTimeMinutes", recipe.PrepTimeMinutes },
                { "instructions", recipe.Instructions },
                { "averageRating", recipe.AverageRating },
                { "imageUrl", recipe.ImageUrl ?? string.Empty },
                { "is_approved", recipe.IsApproved ? 1 : 0 }
            };
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "recipeId", recipe.RecipeId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(Recipes recipe)
        {
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "recipeId", recipe.RecipeId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<Recipes> SelectByPkAsync(int id)
        {
            Dictionary<string, object> p = new Dictionary<string, object>
            {
                { "recipeId", id }
            };
            List<Recipes> list = (List<Recipes>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }
    }
}