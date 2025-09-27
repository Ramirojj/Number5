using Microsoft.EntityFrameworkCore;
///////
/// 
/// 
/// 
/// 
/// 
/// 
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();
////////////////////
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
////////
/// 
/// 
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration["Data:Blog:ConnectionString"]));
/// 

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();