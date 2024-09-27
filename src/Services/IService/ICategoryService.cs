using System;
using Services.Models;

namespace Services.IService
{
	public interface ICategoryService
	{
		Task<List<Category>> GetCategoriesByProjectIdAsync(Guid projectId);

		Task AddCategoriesToProjectAsync(Guid projectId);

    }
}

