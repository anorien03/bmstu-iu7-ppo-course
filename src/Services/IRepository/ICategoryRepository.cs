using System;
using Services.Models;

namespace Services.IRepository
{
	public interface ICategoryRepository
	{
		Task<List<Category>> GetRangeByProjectIdAsync(int projectId);

        Task<Category?> GetByIdAsync(int categoryId);

        Task AddRangeAsync(List<Category> categories);
	}
}

