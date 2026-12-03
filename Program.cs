using LawnLogic.Data;
using LawnLogic.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddDbContext<LawnLogicDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient<INoaaWeatherService, NoaaWeatherService>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("LawnLogic-StudentApp/1.0 (school-project; contact: student@example.com)");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/geo+json");
    client.Timeout = TimeSpan.FromSeconds(12);
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LawnLogicDbContext>();
    Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "App_Data"));
    db.Database.EnsureCreated();
    DemoData.Seed(db);
    ExtraDemoData.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
