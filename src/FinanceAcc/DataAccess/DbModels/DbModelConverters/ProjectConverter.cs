using System;
using FinanceAcc.Models;

namespace FinanceAcc.DataAccess.DbModels.DbModelConverters
{
	public class ProjectConverter
	{
        public static ProjectDbModel ConvertToDbModel(Project project)
        {
            return new ProjectDbModel(
                id: project.Id,
                name: project.Name);
        }


        public static Project ConvertFromDbModel(ProjectDbModel project)
        {
            return new Project(
                id: project.Id,
                name: project.Name);
        }
    }
}

