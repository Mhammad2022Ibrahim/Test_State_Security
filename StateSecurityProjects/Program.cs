using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

var movementCarsConnection = builder.Configuration.GetConnectionString("MovementCarsConnection")
    ?? throw new InvalidOperationException("Connection string 'MovementCarsConnection' was not found.");

builder.Services.AddDbContext<MovementCarsContext>(options =>
    options.UseMySql(movementCarsConnection, ServerVersion.AutoDetect(movementCarsConnection)));

builder.Services.AddDbContext<DawemContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
