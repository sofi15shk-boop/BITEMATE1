using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
        public class Household_Inventory
        {
            public int HouseholdId { get; set; }
            public int IngredientId { get; set; }
            public float Quantity { get; set; }
            public bool IsInShoppingList { get; set; }
        }
}
