<<<<<<<< HEAD:src/PostgresqlDataAccess/AddNpgsqlRepositoriesExtension.cs
using System;
using DataAccess.Postgresql.Repository;
|||||||| parent of b99934e (Revert "Добавление репозиториев и контекста для MongoDb"):src/DataAccess/Postgresql/AddNpgsqlRepositoriesExtension.cs
﻿using System;
using DataAccess.Postgresql.Repository;
========
﻿using System;
using DataAccess.Repository;
>>>>>>>> b99934e (Revert "Добавление репозиториев и контекста для MongoDb"):src/DataAccess/AddRepositoriesExtension.cs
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

