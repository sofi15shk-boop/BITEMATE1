using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBL
{
    // ==========================================
    // 4. IngredientsDB
    // ==========================================
    public class IngredientsDB : BaseDB<Ingredients>
    {
        protected override string GetTableName() => "INGREDIENTS";
        protected override string GetPrimaryKeyName() => "ingredientId";

        protected override async Task<Ingredients> CreateModelAsync(object[] row)
        {
            Ingredients ing = new Ingredients();
            ing.IngredientId = int.Parse(row[0].ToString());
            ing.Name = row[1]?.ToString() ?? string.Empty;
            ing.Category = row[2]?.ToString() ?? string.Empty;

            if (row.Length > 3 && int.TryParse(row[3]?.ToString(), out int cal))
            {
                ing.Calories = cal;
            }
            if (row.Length > 4 && row[4] != null && row[4] != DBNull.Value)
            {
                ing.IsApproved = Convert.ToBoolean(row[4]);
            }

            ing.IsVegan = row.Length > 5 && row[5] != null && row[5] != DBNull.Value && Convert.ToBoolean(row[5]);
            ing.IsVegetarian = row.Length > 6 && row[6] != null && row[6] != DBNull.Value && Convert.ToBoolean(row[6]);
            ing.Protein = row.Length > 7 && row[7] != null && row[7] != DBNull.Value ? Convert.ToInt32(row[7]) : 0;
            ing.HasSesame = row.Length > 8 && row[8] != null && row[8] != DBNull.Value && Convert.ToBoolean(row[8]);
            if (row.Length > 9 && float.TryParse(row[9]?.ToString(), out float sugar))
                ing.Sugar = sugar;

            if (row.Length > 10 && float.TryParse(row[10]?.ToString(), out float sodium))
                ing.Sodium = sodium;

            if (row.Length > 11 && float.TryParse(row[11]?.ToString(), out float satFat))
                ing.SaturatedFat = satFat;
            ing.Allergies = row.Length > 12 && row[12] != null && row[12] != DBNull.Value ? row[12].ToString() : string.Empty;

            return ing;
        }

        public async Task<List<Ingredients>> GetAllAsync()
        {
            return (List<Ingredients>)await SelectAllAsync();
        }

        public async Task<Ingredients> InsertGetObjAsync(Ingredients ing)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "name", ing.Name },
                { "category", ing.Category },
                { "calories", ing.Calories },
                { "is_approved", ing.IsApproved ? 1 : 0 }
            };
            return (Ingredients)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Ingredients ing)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "name", ing.Name },
                { "category", ing.Category },
                { "calories", ing.Calories },
                { "is_approved", ing.IsApproved ? 1 : 0 }
            };
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "ingredientId", ing.IngredientId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(Ingredients ing)
        {
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "ingredientId", ing.IngredientId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<Ingredients> SelectByPkAsync(int id)
        {
            Dictionary<string, object> p = new Dictionary<string, object> { { "ingredientId", id } };
            List<Ingredients> list = (List<Ingredients>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }
    }
}
