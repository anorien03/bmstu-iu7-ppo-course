using System;
using DataAccess.Postgresql.Repository;
using Microsoft.Extensions.DependencyInjection;
using PostgresqlDataAccess.Repository;
using Services.IRepository;

namespace DataAccess
{
	public static class AddNpgsqlRepositoriesExtension
	{
		public static void AddNpgsqlRepositories(this IServiceCollection serviceCollection)
		{
            serviceCollection.AddTransient<IUserRepository, UserRepository>();
            serviceCollection.AddTransient<IProjectRepository, ProjectRepository>();
            serviceCollection.AddTransient<IProjectMemberRepository, ProjectMemberRepository>();
            serviceCollection.AddTransient<ICategoryRepository, CategoryRepository>();
            serviceCollection.AddTransient<IRecordRepository, RecordRepository>();
            serviceCollection.AddTransient<IAimRepository, AimRepository>();
        }
	}
}

