using System;
using DataAccess;
using DataAccess.DatabaseContext;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.IRepository;
using Services.IService;
using Services.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FinanceAcc.TechUi
{
	public class ServiceProviderExtension
	{
        public readonly ServiceProvider _serviceProvider;


        public ServiceProviderExtension()
        {
            IServiceCollection _serviceCollection = new ServiceCollection();
            _serviceCollection.AddRepositories();
            AddServices(_serviceCollection);
            AddDatabaseContext(_serviceCollection);
            _serviceProvider = _serviceCollection.BuildServiceProvider();
        }


        private static void AddServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IProjectService, ProjectService>();
            serviceCollection.AddTransient<IAuthService, AuthService>();
            serviceCollection.AddTransient<ICategoryService, CategoryService>();
            serviceCollection.AddTransient<IRecordService, RecordService>();
        }


        private static void AddDatabaseContext(IServiceCollection serviceCollection)
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("config.json")
            .Build();

            serviceCollection.AddDbContext<ApplicationContext>(
                opt => opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));
        }


        public IAuthService GetAuthService()
        {
            var authService = _serviceProvider.GetService<IAuthService>();
            if (authService == null)
                throw new NotImplementedException("Service is not initialized");

            return authService;
        }


        public IProjectService GetProjectService()
        {
            var projectService = _serviceProvider.GetService<IProjectService>();
            if (projectService == null)
               throw new NotImplementedException("Service is not initialized");

            return projectService;
            
        }


        public IRecordService GetRecordService()
        {
            var recordService = _serviceProvider.GetService<IRecordService>();
            if (recordService == null)
                throw new NotImplementedException("Service is not initialized");

            return recordService;

        }


        public ICategoryService GetCategoryService()
        {
            var categoryService = _serviceProvider.GetService<ICategoryService>();
            if (categoryService == null)
                throw new NotImplementedException("Service is not initialized");

            return categoryService;

        }


        public IUserService GetUserService()
        {
            var userService = _serviceProvider.GetService<IUserService>();
            if (userService == null)
                throw new NotImplementedException("Service is not initialized");

            return userService;

        }


    }
}

