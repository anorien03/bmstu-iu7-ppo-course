using System;
using DataAccess.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Services.IRepository;

namespace DataAccess.MongoDB
{
	public static class AddMongoDbRepositoriesExtension
	{
        public static void AddMongoDbRepositories(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IUserRepository, UserRepository>();
            serviceCollection.AddTransient<IProjectRepository, ProjectRepository>();
            serviceCollection.AddTransient<IProjectMemberRepository, ProjectMemberRepository>();
            serviceCollection.AddTransient<ICategoryRepository, CategoryRepository>();
            serviceCollection.AddTransient<IRecordRepository, RecordRepository>();
        }
    }
}

