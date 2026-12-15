using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Support both appsettings.json and Railway environment variables
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

var movementCarsConnection =
    builder.Configuration.GetConnectionString("MovementCarsConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__MovementCarsConnection")
    ?? throw new InvalidOperationException("Connection string 'MovementCarsConnection' was not found.");

var serverVersion = new MySqlServerVersion(new Version(8, 0, 0));

builder.Services.AddDbContext<DawemContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddDbContext<MovementCarsContext>(options =>
    options.UseMySql(movementCarsConnection, serverVersion));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
