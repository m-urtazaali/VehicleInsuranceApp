using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using VehicleInsuranceApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<VehicleInsuranceAppContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();
var env = app.Environment;

// 👇 Correct order: static files first
app.UseStaticFiles();

// 👇 Now setup Rotativa
RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");

// Session must be after static files but before routing
app.UseSession();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthorization();

// Optional: redirect to login on default launch
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
