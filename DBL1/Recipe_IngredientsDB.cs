using Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DBL
{
    public class Recipe_IngredientsDB : BaseDB<Recipe_Ingredients>
    {
        protected override string GetTableName() => "RECIPE_INGREDIENTS";
        protected override string GetPrimaryKeyName() => "recipeId";

        protected override async Task<Recipe_Ingredients> CreateModelAsync(object[] row)
        {
            Recipe_Ingredients ri = new Recipe_Ingredients();
            ri.RecipeId = int.Parse(row[0].ToString());
            ri.IngredientId = int.Parse(row[1].ToString());

            if (row.Length > 2 && double.TryParse(row[2]?.ToString(), out double amt))
                ri.AmountRequired = amt;

            if (row.Length > 3 && row[3] != null && int.TryParse(row[3].ToString(), out int uId))
                ri.UnitId = uId;

            return ri;
        }

        public async Task<List<Recipe_Ingredients>> GetAllAsync()
        {
            return (List<Recipe_Ingredients>)await SelectAllAsync();
        }

        public async Task<Recipe_Ingredients> InsertGetObjAsync(Recipe_Ingredients ri)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "recipeId", ri.RecipeId },
                { "ingredientId", ri.IngredientId },
                { "amountRequired", ri.AmountRequired },
                { "unitId", ri.UnitId.HasValue ? (object)ri.UnitId.Value : DBNull.Value }
            };
            return (Recipe_Ingredients)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Recipe_Ingredients ri)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "amountRequired", ri.AmountRequired },
                { "unitId", ri.UnitId.HasValue ? (object)ri.UnitId.Value : DBNull.Value }
            };
            // זיהוי השורה לפי המפתח המורכב: recipeId + ingredientId
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "recipeId", ri.RecipeId.ToString() },
                { "ingredientId", ri.IngredientId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(Recipe_Ingredients ri)
        {
            // מחיקה לפי המפתח המורכב: recipeId + ingredientId
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "recipeId", ri.RecipeId.ToString() },
                { "ingredientId", ri.IngredientId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<Recipe_Ingredients> SelectByPkAsync(int recipeId, int ingredientId)
        {
            Dictionary<string, object> p = new Dictionary<string, object>
            {
                { "recipeId", recipeId },
                { "ingredientId", ingredientId }
            };
            List<Recipe_Ingredients> list = (List<Recipe_Ingredients>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }
    }
}