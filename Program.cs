using Microsoft.EntityFrameworkCore;
using AfetYardımPlatformu.Models;

var builder = WebApplication.CreateBuilder(args);

// Servisleri ekle
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddDbContext<AfetDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AfetDb")));
builder.Services.Configure<OpenAIOptions>(builder.Configuration.GetSection("OpenAI"));

var app = builder.Build();

// Pipeline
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
