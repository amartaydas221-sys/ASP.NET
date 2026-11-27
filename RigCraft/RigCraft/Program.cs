using Microsoft.EntityFrameworkCore;
using RigCraft.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC Services
builder.Services.AddControllersWithViews();

// Register SQL Server DbContext
builder.Services.AddDbContext<RigCraftDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RigCraftDbContext")));

// Configure Memory Cache & Session for Cart & PC Builder
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".RigCraft.Session";
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session must be between UseRouting and UseAuthorization
app.UseSession();

app.UseAuthorization();

// Default Route: Launches straight to the PC Builder
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PcBuilder}/{action=Index}/{id?}");

app.Run();