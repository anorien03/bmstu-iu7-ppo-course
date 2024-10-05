using System;
using DataAccess;
using DataAccess.DatabaseContext;
using DataAccess.MongoDB;
using DataAccess.MongoDB.DatabaseContext;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Serilog;
using Services.IService;
using Services.Services;


var builder = WebApplication.CreateBuilder(args);
var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .CreateLogger();
builder.Services.AddSerilog();

builder.Host.UseSerilog();



builder.Services.AddMvc();

builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IProjectService, ProjectService>();
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<ICategoryService, CategoryService>();
builder.Services.AddTransient<IRecordService, RecordService>();
builder.Services.AddTransient<IAimService, AimService>();

builder.Services.AddRazorPages();


var dbProvider = config.GetSection("App").GetSection("DbProvider").Value;
if (dbProvider != null && dbProvider.Equals("MongoDb"))
{
    var client = new MongoClient(config.GetSection("MongoDb").GetConnectionString("DefaultConnection"));

    builder.Services.AddSingleton<IMongoClient>(client);
    builder.Services.AddSingleton<IConfiguration>(config);
    builder.Services.AddSingleton<MongoContext>();
    builder.Services.AddMongoDbRepositories();
}
else if (dbProvider != null && dbProvider == "Postgresql")
{
    builder.Services.AddDbContext<ApplicationContext>(
                opt => opt.UseNpgsql(config.GetSection("Postgresql").GetConnectionString("DefaultConnection")));

    builder.Services.AddNpgsqlRepositories();
}


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/login");
builder.Services.AddAuthorization();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();

var app = builder.Build();

app.UseDeveloperExceptionPage();
app.UseStatusCodePages();
app.UseStaticFiles();

app.UseAuthentication(); 
app.UseAuthorization();
app.UseSerilogRequestLogging();


app.UseSession();
//app.UseMvcWithDefaultRoute();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ProjectsList}/{action=GetProjects}");

//app.MapGet("/", () => "Hello World!");

app.Run();

//await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

