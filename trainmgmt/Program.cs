using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC services
builder.Services.AddControllersWithViews();

// Database connection
var connectionString =
    builder.Configuration.GetConnectionString("TrainConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "TrainConnection is missing from appsettings.json.");
}

// Register Train Database Context
builder.Services.AddDbContext<TrainManagementContext>(options =>
    options.UseSqlServer(connectionString));

// Register Passenger Database Context
builder.Services.AddDbContext<TrainFormContext>(options =>
    options.UseSqlServer(connectionString));

// Session configuration
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Build application
var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
