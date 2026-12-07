using GarmentsOrderAndShipmentTrackingManagementSystem.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GarmentsTrackingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetSection("DbConnections")["Local"]));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GarmentsTrackingDbContext>();
    if (!db.ApplicationUsers.Any(u => u.Role == "Admin"))
    {
        var hasher = new PasswordHasher<ApplicationUser>();
        var admin = new ApplicationUser
        {
            FullName = "System Administrator",
            Email = "admin@garmentstracking.local",
            UserName = "admin",
            Role = "Admin",
            IsActive = true
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
        db.ApplicationUsers.Add(admin);
        db.SaveChanges();
    }
}

app.Run();
