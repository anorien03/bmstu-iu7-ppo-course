using System;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.MongoDB.DatabaseContext;
using MongoDB.Driver;
using Services.IRepository;
using Services.Models;

namespace DataAccess.MongoDB.Repositories
{
	public class CategoryRepository : ICategoryRepository
    {
        private readonly MongoContext _context;
        private readonly IMongoCollection<CategoryDbModel> _categoriesCollection;

        public CategoryRepository(MongoContext context)
        {
            _context = context;
            _categoriesCollection = _context.GetCategoriesCollection();
        }


        public async Task AddRangeAsync(List<Category> categories)
        {
            var categoriesDb = categories.Select(CategoryConverter.ConvertToDbModel);
            await _categoriesCollection.InsertManyAsync(categoriesDb);
        }


        public async Task<Category?> GetByIdAsync(Guid categoryId)
        {
            var category = (await _categoriesCollection.FindAsync(c => c.Id == categoryId)).FirstOrDefault();
            return category != null ? CategoryConverter.ConvertFromDbModel(category) : null;
        }


        public async Task<List<Category>> GetRangeByProjectIdAsync(Guid projectId)
        {
            return (await _categoriesCollection.FindAsync(u => u.ProjectId == projectId)).ToList()
            .Select(CategoryConverter.ConvertFromDbModel)
            .ToList();
        }
    }
}

