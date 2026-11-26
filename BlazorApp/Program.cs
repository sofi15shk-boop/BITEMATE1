using BlazorApp.Components;
using BiteMate.Web.Services; // 1. ייבוא תיקיית ה-Services
using DBL;

namespace BlazorApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // =========================================================
            // 2. רישום שירות התקשורת וה-HttpClient
            // =========================================================
            // שימי לב: החליפי את הפורט 7293 בפורט האמיתי שבו ה-Web API שלך רץ
            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7293/")
            });

            // רישום ה-ApiService כדי שיהיה זמין לכל דפי ה-Blazor
            builder.Services.AddScoped<ApiService>();
            // =========================================================

            builder.Services.AddScoped<UsersDB>();
            builder.Services.AddScoped<IngredientsDB>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error", createScopeForErrors: true);
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found");
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}