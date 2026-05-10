using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using DevTrackSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Database Context with MySQL as primary and SQLite as fallback
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
bool isMySqlAvailable = false;

if (!string.IsNullOrEmpty(connectionString))
{
    try 
    {
        // Quick check for MySQL availability
        using (var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
        {
            connection.Open();
            isMySqlAvailable = true;
        }
    }
    catch { /* MySQL not available or access denied */ }
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (isMySqlAvailable)
    {
        options.UseMySQL(connectionString);
    }
    else
    {
        // Fallback to SQLite so the user can test the app immediately
        options.UseSqlite("Data Source=devtrack.db");
    }
});

// FIX: Use AddIdentity instead of AddDefaultIdentity to work with your custom AuthController
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3; // Low security for testing
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/AccessDenied";
});

// Register Custom Services
builder.Services.AddScoped<IProgressService, ProgressService>();
builder.Services.AddScoped<IAIChatService, AIChatService>();
builder.Services.AddScoped<ISkillScoringService, SkillScoringService>();
builder.Services.AddScoped<ITaskEvaluationService, TaskEvaluationService>();
builder.Services.AddScoped<IJobMatchingService, JobMatchingService>();
builder.Services.AddScoped<ITrackGenerationService, TrackGenerationService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICertificationService, CertificationService>();
builder.Services.AddHttpClient<IGeminiService, GeminiService>();
builder.Services.AddHostedService<MarketAlignmentService>();

var app = builder.Build();

// SEED DATA: Roles and Admin User
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Initialize your basic DB tables
        DbInitializer.Initialize(context);

        // Seed Roles (Admin/Student) and Admin User
        await DbSeeder.SeedDefaultUserAndRoles(services);
    }
    catch (System.Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during DB seeding.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();