using E_LearningV3;
using E_LearningV3.Models;
using E_LearningV3.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireUppercase = false;
});

// Database Context
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<IClaimsTransformation, PrStClaimsTransformation>();
builder.Services.AddScoped<ChapterService>();
builder.Services.AddScoped<ContentService>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddScoped<CertificateService>();
builder.Services.AddSingleton<TestimonialService>();

QuestPDF.Settings.License = LicenseType.Community;

// Forcer Kestrel à n'écouter que sur http://localhost:5096
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5096); // uniquement HTTP sur le port 5096
});

// Optionnel : utiliser UseUrls comme sécurité supplémentaire
builder.WebHost.UseUrls("http://localhost:5096");

var app = builder.Build();

// Ensure required roles exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("RoleSeeder");
        string[] roles = new[] { "Prof", "Student", "Admin" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var res = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (res.Succeeded)
                {
                    logger.LogInformation($"Created role: {roleName}");
                }
                else
                {
                    logger.LogWarning($"Failed to create role {roleName}: {string.Join(",", res.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RoleSeeder");
        logger.LogError(ex, "An error occurred creating roles");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
// Désactivé : redirection HTTPS (on veut rester en HTTP uniquement)
// app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// La section suivante était probablement dans un fichier launchSettings.json, 
// mais a été fournie ici à titre d'information sur les profils de lancement.
// {    
//   "$schema": "https://json.schemastore.org/launchsettings.json",
//   "profiles": {
//     "http": {
//       "commandName": "Project",
//       "dotnetRunMessages": true,
//       "launchBrowser": true,
//       "applicationUrl": "http://localhost:5097",
//       "environmentVariables": {
//         "ASPNETCORE_ENVIRONMENT": "Development"
//       }
//     },
//     "https": {
//       "commandName": "Project",
//       "dotnetRunMessages": true,
//       "launchBrowser": true,
//       "applicationUrl": "https://localhost:7123;http://localhost:5097",
//       "environmentVariables": {
//         "ASPNETCORE_ENVIRONMENT": "Development"
//       }
//     }
//   }
// }
