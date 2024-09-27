using DataAccess;
using DataAccess.DatabaseContext;
<<<<<<< HEAD
=======
using DataAccess.MongoDB;
using DataAccess.MongoDB.DatabaseContext;
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.IService;
using Services.Services;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace FinanceAcc.TechUi
{
    public class ServiceProviderExtension
	{
        public readonly ServiceProvider _serviceProvider;


        public ServiceProviderExtension()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("config.json")
            .AddEnvironmentVariables()
            .Build();

            IServiceCollection _serviceCollection = new ServiceCollection();
            AddSerilog(config, _serviceCollection);
<<<<<<< HEAD
            _serviceCollection.AddRepositories();
            AddServices(_serviceCollection);
            AddDatabaseContext(config, _serviceCollection);
=======
            AddServices(_serviceCollection);
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

            var dbProvider = config.GetSection("App").GetSection("DbProvider").Value;
            if (dbProvider != null && dbProvider.Equals("MongoDb"))
                AddMongoDatabaseContext(config, _serviceCollection);
            else if (dbProvider != null && dbProvider == "Postgresql")
                AddNpgsqlDatabaseContext(config, _serviceCollection);
            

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


        private static void AddDatabaseContext(IConfiguration config, IServiceCollection serviceCollection)
        {
            serviceCollection.AddDbContext<ApplicationContext>(
<<<<<<< HEAD
                opt => opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));
=======
                opt => opt.UseNpgsql(config.GetSection("Postgresql").GetConnectionString("DefaultConnection")));

            serviceCollection.AddNpgsqlRepositories();
        }


        private static void AddMongoDatabaseContext(IConfiguration config, IServiceCollection serviceCollection)
        {
            var client = new MongoClient(config.GetSection("MongoDb").GetConnectionString("DefaultConnection"));

            serviceCollection.AddSingleton<IMongoClient>(client);
            serviceCollection.AddSingleton<IConfiguration>(config);
            serviceCollection.AddSingleton<MongoContext>();

            serviceCollection.AddMongoDbRepositories();
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)
        }


        private static void AddSerilog(IConfiguration config, IServiceCollection serviceCollection)
        {
            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .CreateLogger();


            serviceCollection.AddLogging(builder =>
            {
                builder.AddSerilog(Log.Logger, true);
            });
        }



        public IAuthService GetAuthService()
        {
            return _serviceProvider.GetRequiredService<IAuthService>();
        }


        public IProjectService GetProjectService()
        {
            return _serviceProvider.GetRequiredService<IProjectService>();
            
        }


        public IRecordService GetRecordService()
        {
            return _serviceProvider.GetRequiredService<IRecordService>();

        }


        public ICategoryService GetCategoryService()
        {
            return _serviceProvider.GetRequiredService<ICategoryService>();

        }


        public IUserService GetUserService()
        {
            return _serviceProvider.GetRequiredService<IUserService>();

        }


    }
}

