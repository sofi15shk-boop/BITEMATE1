using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBL
{
    public class Household_InventoryDB : BaseDB<Household_Inventory>
    {
        protected override string GetTableName() => "HOUSEHOLD_INVENTORY";
        protected override string GetPrimaryKeyName() => "householdId";

        protected override async Task<Household_Inventory> CreateModelAsync(object[] row)
        {
            Household_Inventory hi = new Household_Inventory();
            hi.HouseholdId = int.Parse(row[0].ToString());
            hi.IngredientId = int.Parse(row[1].ToString());
            hi.Quantity = float.Parse(row[2].ToString());
            hi.IsInShoppingList = bool.Parse(row[3].ToString());
            return hi;
        }

        public async Task<List<Household_Inventory>> GetAllAsync()
        {
            return (List<Household_Inventory>)await SelectAllAsync();
        }

        public async Task<Household_Inventory> InsertGetObjAsync(Household_Inventory hi)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "householdId", hi.HouseholdId },
                { "ingredientId", hi.IngredientId },
                { "quantity", hi.Quantity },
                { "isInShoppingList", hi.IsInShoppingList }
            };
            return (Household_Inventory)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Household_Inventory item)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "quantity", item.Quantity },
                { "isInShoppingList", item.IsInShoppingList }
            };
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "householdId", item.HouseholdId.ToString() },
                { "ingredientId", item.IngredientId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(Household_Inventory item)
        {
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
               { "householdId", item.HouseholdId.ToString() },
                { "ingredientId", item.IngredientId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<Household_Inventory> SelectByPkAsync(int householdId, int ingredientId)
        {
            Dictionary<string, object> p = new Dictionary<string, object>
            {
                { "householdId", householdId },
                { "ingredientId", ingredientId }
            };
            List<Household_Inventory> list = (List<Household_Inventory>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }
    }
}
