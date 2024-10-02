using System;
using DataAccess;
using DataAccess.DatabaseContext;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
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

builder.Services.AddRazorPages();


builder.Services.AddDbContext<ApplicationContext>(
                opt => opt.UseNpgsql(config.GetSection("Postgresql").GetConnectionString("DefaultConnection")));
builder.Services.AddNpgsqlRepositories();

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

