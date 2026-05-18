using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Infrastructure;
using DentalClinic.Infrastructure.Data;
using DentalClinic.Infrastructure.Options;
using DentalClinic.Infrastructure.Seeders;
using DentalClinic.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── EF Core – SQLite ──────────────────────────────────────────────────────────
builder.Services.AddDbContext<DentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=DentalClinic.db"));

// ── ASP.NET Core Identity ─────────────────────────────────────────────────────
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Relaxed password rules for development — tighten in production
    options.Password.RequireDigit           = false;
    options.Password.RequiredLength         = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase       = false;
    options.Password.RequireLowercase       = false;

    options.SignIn.RequireConfirmedAccount   = false;
    options.SignIn.RequireConfirmedEmail     = false;

    options.User.RequireUniqueEmail         = true;
})
.AddEntityFrameworkStores<DentalDbContext>();

// ── Cookie settings ───────────────────────────────────────────────────────────
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath         = "/Account/Login";
    options.LogoutPath        = "/Account/Logout";
    options.AccessDeniedPath  = "/Account/AccessDenied";
    options.ExpireTimeSpan    = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly   = true;
    options.Cookie.Name       = "DentalClinic.Auth";
});

// ── Unit of Work & Repositories ───────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── AutoMapper ────────────────────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// ── Email / Notifications ─────────────────────────────────────────────────────
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(EmailSettings.SectionName));
builder.Services.AddScoped<INotificationService, EmailService>();

// ── MVC ───────────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ── Run pending migrations + seed data on startup ────────────────────────────
await ApplyMigrationsAndSeedAsync(app);

// ── HTTP pipeline ─────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// ── Local function: migrate + seed ────────────────────────────────────────────
static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
{
    using var scope  = app.Services.CreateScope();
    var services     = scope.ServiceProvider;
    var logger       = services.GetRequiredService<ILogger<Program>>();
    var db           = services.GetRequiredService<DentalDbContext>();

    try
    {
        logger.LogInformation("Applying pending EF Core migrations…");
        await db.Database.MigrateAsync();
        logger.LogInformation("Migrations applied successfully.");

        logger.LogInformation("Running DataSeeder…");
        await DataSeeder.SeedAsync(db, logger);
        logger.LogInformation("DataSeeder completed.");

        // ── Seed default admin user ───────────────────────────────────────
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Create Admin role if it doesn't exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            logger.LogInformation("Created 'Admin' role.");
        }

        // Create default admin user
        const string adminEmail    = "admin@clinicadental.com";
        const string adminPassword = "Admin123!";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new IdentityUser
            {
                UserName       = adminEmail,
                Email          = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
                logger.LogInformation("Seeded admin user: {Email} / {Password}", adminEmail, adminPassword);
            }
            else
            {
                logger.LogWarning("Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}
