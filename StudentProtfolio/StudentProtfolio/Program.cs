using Microsoft.EntityFrameworkCore;
using StudentProtfolio.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add MVC Controllers with Views
builder.Services.AddControllersWithViews();

// 2. Read connection string (with fallback if appsettings fails to load)
var connectionString = builder.Configuration.GetConnectionString("StudentPortfolioDbContext")
    ?? "Data Source=localhost\\SQL2025;Initial Catalog=StudentPortfolioDb;TrustServerCertificate=True;Integrated Security=True;";

builder.Services.AddDbContext<StudentPortfolioDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3. Conventional routing with default student ID = 1
//  CORRECT
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Portfolio}/{action=Dashboard}/{id?}");

app.Run();