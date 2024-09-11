using System;
using Services.Models;

namespace Services.IService
{
	public interface ICategoryService
	{
		Task<List<Category>> GetCategoriesByProjectIdAsync(int projectId);

		Task AddCategoriesToProjectAsync(int projectId);

    }
}

