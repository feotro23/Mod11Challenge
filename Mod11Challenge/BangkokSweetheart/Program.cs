using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Services;

// ============================================================
// Program.cs — Bangkok Sweetheart Web Application Entry Point
// ============================================================
// This file configures all services (DI container) and the
// HTTP request pipeline for the ASP.NET Core Razor Pages app.
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// --- DATABASE CONFIGURATION ---
// Using SQLite for simplicity — the database file is created automatically.
// For production, swap to SQL Server or PostgreSQL.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=bangkoksweetheart.db"
    ));

// --- IDENTITY CONFIGURATION ---
// Adds user registration, login, logout, and role-based authorization.
// Uses the default IdentityUser class (email, password, etc.)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    // Password requirements — relaxed for development
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // Email confirmation not required for dev
    options.SignIn.RequireConfirmedAccount = false;

    // Lockout settings for security
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddRoles<IdentityRole>()  // Enable role-based authorization (Admin, Customer)
.AddEntityFrameworkStores<ApplicationDbContext>();

// --- RAZOR PAGES ---
builder.Services.AddRazorPages(options =>
{
    // Require authentication for admin management pages
    options.Conventions.AuthorizeFolder("/Sweets", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Events", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Admin", "AdminPolicy");
});

// --- AUTHORIZATION POLICIES ---
// Define a policy that requires the "Admin" role
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));
});

// --- GOOGLE CALENDAR SERVICE ---
// Fetches events from the boss's public Google Calendar
builder.Services.AddHttpClient<GoogleCalendarService>();

// --- COOKIE CONFIGURATION ---
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// --- APPLY MIGRATIONS & SEED DATA ON STARTUP ---
// This ensures the database is created and populated automatically.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    // Seed an Admin role and default admin user
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Create the Admin role if it doesn't exist
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Create a default admin user for testing
    var adminEmail = "admin@bangkoksweetheart.com";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(adminUser, "Admin123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// --- HTTP PIPELINE CONFIGURATION ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();       // Serve wwwroot files (CSS, images, JS)
app.UseRouting();
app.UseAuthentication();    // Must come before UseAuthorization
app.UseAuthorization();
app.MapRazorPages();        // Map all Razor Pages

app.Run();
