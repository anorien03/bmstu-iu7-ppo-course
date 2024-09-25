using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Postgresql.Repository
{
	public class CategoryRepository: ICategoryRepository
	{
        private readonly ApplicationContext _context;
        public CategoryRepository(ApplicationContext context)
        {
            _context = context;
		}


        public async Task AddRangeAsync(List<Category> categories)
        {
            var categoriesDb = categories.Select(CategoryConverter.ConvertToDbModel);
            await _context.Categories.AddRangeAsync(categoriesDb);
            await _context.SaveChangesAsync();
        }


        public async Task<Category?> GetByIdAsync(Guid categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            return category != null ? CategoryConverter.ConvertFromDbModel(category) : null;
        }


        public async Task<List<Category>> GetRangeByProjectIdAsync(Guid projectId)
        {
            return await _context.Categories.Where(u => u.ProjectId == projectId)
            .Select(u => CategoryConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }
    }
}

