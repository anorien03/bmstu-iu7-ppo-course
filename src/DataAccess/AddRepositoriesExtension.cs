using System;
using DataAccess.Repository;
using Microsoft.Extensions.DependencyInjection;
using Services.IRepository;

namespace DataAccess
{
	public static class AddRepositoriesExtension
	{
		public static void AddRepositories(this IServiceCollection serviceCollection)
		{
            serviceCollection.AddTransient<IUserRepository, UserRepository>();
            serviceCollection.AddTransient<IProjectRepository, ProjectRepository>();
            serviceCollection.AddTransient<IProjectMemberRepository, ProjectMemberRepository>();
            serviceCollection.AddTransient<ICategoryRepository, CategoryRepository>();
            serviceCollection.AddTransient<IRecordRepository, RecordRepository>();
        }
	}
}

