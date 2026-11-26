using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using DBL;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MyController : ControllerBase
    {
        // ==========================================
        // 1. USERS ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Users>> GetAllUsers()
        {
            UsersDB usersDB = new UsersDB();
            return await usersDB.GetAllAsync();
        }

        [HttpPost]
        //public async Task<int> DeleteUser([FromBody] Users user)
        //{
        //    UsersDB usersDB = new UsersDB();
        //    return await usersDB.DeleteAsync(user);
        //}

        [HttpPost]
        public async Task<int> UpdateUser([FromBody] Users user)
        {
            UsersDB usersDB = new UsersDB();
            return await usersDB.UpdateAsync(user);
        }

        [HttpPost]
        public async Task<Users> InsertUser([FromBody] Users user)
        {
            UsersDB usersDB = new UsersDB();
            return await usersDB.InsertGetObjAsync(user);
        }

        [HttpPost("Login")]
        public async Task<Users> Login([FromBody] Users user)
        {
            UsersDB usersDB = new UsersDB();
            List<Users> users = await usersDB.GetAllAsync();

            foreach (Users u in users)
            {
                if (u.Email?.Trim() == user.Email?.Trim() && u.Password?.Trim() == user.Password?.Trim())
                {
                    return u;
                }
            }

            return null;
        }

        // ==========================================
        // 2. HOUSEHOLDS ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Households>> GetAllHouseholds()
        {
            HouseholdsDB houseHoldsDB = new HouseholdsDB();
            return await houseHoldsDB.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<Households> GetHouseholdById(int id)
        {
            HouseholdsDB houseHoldsDB = new HouseholdsDB();
            return await houseHoldsDB.SelectByPkAsync(id);
        }

        [HttpPost]
        public async Task<Households> InsertHousehold([FromBody] Households household)
        {
            HouseholdsDB houseHoldsDB = new HouseholdsDB();
            return await houseHoldsDB.InsertGetObjAsync(household);
        }

        [HttpPost]
        public async Task<int> UpdateHousehold([FromBody] Households household)
        {
            HouseholdsDB houseHoldsDB = new HouseholdsDB();
            return await houseHoldsDB.UpdateAsync(household);
        }

        [HttpPost]
        public async Task<int> DeleteHousehold([FromBody] Households household)
        {
            HouseholdsDB houseHoldsDB = new HouseholdsDB();
            return await houseHoldsDB.DeleteAsync(household);
        }

        // ==========================================
        // 3. USER_HOUSEHOLDS ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<User_Households>> GetAllUserHouseholds()
        {
            User_HouseholdsDB db = new User_HouseholdsDB();
            return await db.GetAllAsync();
        }

        [HttpPost]
        public async Task<User_Households> InsertUserHousehold([FromBody] User_Households userHousehold)
        {
            User_HouseholdsDB db = new User_HouseholdsDB();
            return await db.InsertGetObjAsync(userHousehold);
        }

        [HttpPost]
        public async Task<int> UpdateUserHousehold([FromBody] User_Households userHousehold)
        {
            User_HouseholdsDB db = new User_HouseholdsDB();
            return await db.UpdateAsync(userHousehold);
        }

        [HttpPost]
        public async Task<int> DeleteUserHousehold([FromBody] User_Households userHousehold)
        {
            User_HouseholdsDB db = new User_HouseholdsDB();
            return await db.DeleteAsync(userHousehold);
        }

        // ==========================================
        // 4. INGREDIENTS ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Ingredients>> GetAllIngredients()
        {
            IngredientsDB ingredientsDB = new IngredientsDB();
            return await ingredientsDB.GetAllAsync();
        }

        [HttpPost]
        public async Task<Ingredients> InsertIngredient([FromBody] Ingredients ingredient)
        {
            IngredientsDB ingredientsDB = new IngredientsDB();
            return await ingredientsDB.InsertGetObjAsync(ingredient);
        }

        [HttpPost]
        public async Task<int> UpdateIngredient([FromBody] Ingredients ingredient)
        {
            IngredientsDB ingredientsDB = new IngredientsDB();
            return await ingredientsDB.UpdateAsync(ingredient);
        }

        [HttpPost]
        public async Task<int> DeleteIngredient([FromBody] Ingredients ingredient)
        {
            IngredientsDB ingredientsDB = new IngredientsDB();
            return await ingredientsDB.DeleteAsync(ingredient);
        }

        // ==========================================
        // 5. HOUSEHOLD_INVENTORY ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Household_Inventory>> GetAllHouseholdInventory()
        {
            Household_InventoryDB db = new Household_InventoryDB();
            return await db.GetAllAsync();
        }

        [HttpPost]
        public async Task<Household_Inventory> InsertHouseholdInventory([FromBody] Household_Inventory inventoryItem)
        {
            Household_InventoryDB db = new Household_InventoryDB();
            return await db.InsertGetObjAsync(inventoryItem);
        }

        [HttpPost]
        public async Task<int> UpdateHouseholdInventory([FromBody] Household_Inventory inventoryItem)
        {
            Household_InventoryDB db = new Household_InventoryDB();
            return await db.UpdateAsync(inventoryItem);
        }

        [HttpPost]
        public async Task<int> DeleteHouseholdInventory([FromBody] Household_Inventory inventoryItem)
        {
            Household_InventoryDB db = new Household_InventoryDB();
            return await db.DeleteAsync(inventoryItem);
        }

        // ==========================================
        // 6. RECIPES ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Recipes>> GetAllRecipes()
        {
            RecipesDB recipesDB = new RecipesDB();
            return await recipesDB.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<Recipes> GetRecipeById(int id)
        {
            RecipesDB recipesDB = new RecipesDB();
            return await recipesDB.SelectByPkAsync(id);
        }

        [HttpPost]
        public async Task<Recipes> InsertRecipe([FromBody] Recipes recipe)
        {
            RecipesDB recipesDB = new RecipesDB();
            return await recipesDB.InsertGetObjAsync(recipe);
        }

        [HttpPost]
        public async Task<int> UpdateRecipe([FromBody] Recipes recipe)
        {
            RecipesDB recipesDB = new RecipesDB();
            return await recipesDB.UpdateAsync(recipe);
        }

        [HttpPost]
        public async Task<int> DeleteRecipe([FromBody] Recipes recipe)
        {
            RecipesDB recipesDB = new RecipesDB();
            return await recipesDB.DeleteAsync(recipe);
        }

        // ==========================================
        // 7. RECIPE_INGREDIENTS ENDPOINTS
        // ==========================================

        [HttpGet]
        public async Task<List<Recipe_Ingredients>> GetAllRecipeIngredients()
        {
            Recipe_IngredientsDB db = new Recipe_IngredientsDB();
            return await db.GetAllAsync();
        }

        [HttpPost]
        public async Task<Recipe_Ingredients> InsertRecipeIngredient([FromBody] Recipe_Ingredients recipeIngredient)
        {
            Recipe_IngredientsDB db = new Recipe_IngredientsDB();
            return await db.InsertGetObjAsync(recipeIngredient);
        }

        [HttpPost]
        public async Task<int> UpdateRecipeIngredient([FromBody] Recipe_Ingredients recipeIngredient)
        {
            Recipe_IngredientsDB db = new Recipe_IngredientsDB();
            return await db.UpdateAsync(recipeIngredient);
        }

        [HttpPost]
        public async Task<int> DeleteRecipeIngredient([FromBody] Recipe_Ingredients recipeIngredient)
        {
            Recipe_IngredientsDB db = new Recipe_IngredientsDB();
            return await db.DeleteAsync(recipeIngredient);
        }
        [HttpPut("UpdatePreferences/{userId}")]
        //public async Task<IActionResult> UpdatePreferences(int userId, [FromBody] List<string> preferences)
        //{
        //    if (userId <= 0)
        //    {
        //        return BadRequest("UserId לא תקין.");
        //    }

        //    UsersDB db = new UsersDB();

        //    // שליפת המשתמש הקיים משרת ה-DB
        //    Users user = await db.SelectByPkAsync(userId);
        //    if (user == null)
        //    {
        //        return NotFound("משתמש לא נמצא.");
        //    }

        //    // עדכון שדה ההעדפות
        //    user.Preferences = preferences != null ? string.Join(",", preferences) : "";

        //    // שמירת האובייקט המעודכן במסד הנתונים
        //    await db.UpdateAsync(user);

        //    return Ok();
        //}

        //// 2. עדכון הגבלות תזונה ואלרגיות
        //[HttpPut("UpdateRestrictions/{userId}")]
        //public async Task<IActionResult> UpdateRestrictions(int userId, [FromBody] List<string> restrictions)
        //{
        //    if (userId <= 0)
        //    {
        //        return BadRequest("UserId לא תקין.");
        //    }

        //    UsersDB db = new UsersDB();

        //    // שליפת המשתמש הקיים משרת ה-DB
        //    Users user = await db.SelectByPkAsync(userId);
        //    if (user == null)
        //    {
        //        return NotFound("משתמש לא נמצא.");
        //    }

        //    // עדכון שדה ההגבלות
        //    user.DietaryRestrictions = restrictions != null ? string.Join(",", restrictions) : "";

        //    // שמירת האובייקט המעודכן במסד הנתונים
        //    await db.UpdateAsync(user);

        //    return Ok();
        //}
        //[HttpGet("GetUserByFriendCode/{friendCode}")]
        //public async Task<IActionResult> GetUserByFriendCode(string friendCode)
        //{
        //    if (string.IsNullOrWhiteSpace(friendCode))
        //    {
        //        return BadRequest("קוד חבר אינו תקין.");
        //    }

        //    UsersDB db = new UsersDB();

        //    // שליפת המשתמשים ובדיקה האם קיים משתמש עם ה-FriendCode המבוקש
        //    List<Users> allUsers = await db.GetAllAsync();
        //    Users friend = allUsers.FirstOrDefault(u => u.FriendCode != null &&
        //        u.FriendCode.Equals(friendCode.Trim(), StringComparison.OrdinalIgnoreCase));

        //    if (friend == null)
        //    {
        //        return NotFound("קוד חבר לא נמצא במערכת.");
        //    }

        //    return Ok(friend);
        //}

        [HttpGet("GetAdminStats")]
        public async Task<IActionResult> GetAdminStats()
        {
            UsersDB usersDb = new UsersDB();

            try
            {
                // שליפת הנתונים ישירות מ-UsersDB
                int usersCount = (await usersDb.GetAllAsync())?.Count ?? 0;
                int recipesCount = await usersDb.GetCountByTableAsync("recipes");
                int ingredientsCount = await usersDb.GetCountByTableAsync("ingredients");
                int reportsCount = await usersDb.GetCountByTableAsync("reports");

                var stats = new Dictionary<string, int>
        {
            { "users", usersCount },
            { "recipes", recipesCount },
            { "ingredients", ingredientsCount },
            { "reports", reportsCount }
        };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "שגיאה בשליפת נתוני אדמין: " + ex.Message);
            }
        }
    }
}