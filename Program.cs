
using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();

// Existing Train Management Context
builder.Services.AddDbContext<TrainManagementContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TrainConnection")
    )
);

// Passenger Registration Context
builder.Services.AddDbContext<TrainFormContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TrainConnection")
    )
);

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
