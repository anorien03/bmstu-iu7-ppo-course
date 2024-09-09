using System;
using FinanceAcc.Models;

namespace FinanceAcc.DataAccess.DbModels.DbModelConverters
{
	public class CategoryConverter
	{
        public static CategoryDbModel ConvertToDbModel(Category category)
        {
            return new CategoryDbModel(
                id: category.Id,
                projectId: category.ProjectId,
                name: category.Name);
        }


        public static Category ConvertFromDbModel(CategoryDbModel category)
        {
            return new Category(
                id: category.Id,
                projectId: category.ProjectId,
                name: category.Name);
        }
    }
}

