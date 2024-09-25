using System;
using Services.Models;

namespace Services.IRepository
{
	public interface ICategoryRepository
	{
		Task<List<Category>> GetRangeByProjectIdAsync(Guid projectId);

        Task<Category?> GetByIdAsync(Guid categoryId);

        Task AddRangeAsync(List<Category> categories);
	}
}

