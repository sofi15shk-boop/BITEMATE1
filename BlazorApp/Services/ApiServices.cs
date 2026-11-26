using System.Net.Http.Json;
using Models;

namespace BiteMate.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        // USERS & AUTH
        public async Task<Users?> LoginAsync(Users user)
        {
            var response = await _http.PostAsJsonAsync("https://localhost:7293/api/My/Login", user);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Users>();
            return null;
        }

        public async Task<Users?> RegisterUserAsync(Users user) =>
            (await (await _http.PostAsJsonAsync("https://localhost:7293/api/My/InsertUser", user)).Content.ReadFromJsonAsync<Users>());

        // RECIPES
        public async Task<List<Recipes>> GetAllRecipesAsync() =>
            await _http.GetFromJsonAsync<List<Recipes>>("https://localhost:7293/api/My/GetAllRecipes") ?? new();

        public async Task<Recipes?> GetRecipeByIdAsync(int id) =>
            await _http.GetFromJsonAsync<Recipes>($"https://localhost:7293/api/My/GetRecipeById/{id}");

        // INGREDIENTS & INVENTORY
        public async Task<List<Ingredients>> GetAllIngredientsAsync() =>
            await _http.GetFromJsonAsync<List<Ingredients>>("https://localhost:7293/api/My/GetAllIngredients") ?? new();

        public async Task<List<Household_Inventory>> GetHouseholdInventoryAsync() =>
            await _http.GetFromJsonAsync<List<Household_Inventory>>("https://localhost:7293/api/My/GetAllHouseholdInventory") ?? new();

        public async Task UpdateInventoryItemAsync(Household_Inventory item) =>
            await _http.PostAsJsonAsync("https://localhost:7293/api/My/GetAllHouseholdInventory", item);
    }
}
