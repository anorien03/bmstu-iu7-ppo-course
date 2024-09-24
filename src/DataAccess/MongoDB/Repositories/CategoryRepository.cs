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
            await _categoriesCollection.DeleteManyAsync(u => true);

            var next_id = 1;
            var tmp = _categoriesCollection.Find(_ => true).ToList();
            if (tmp.Count > 0)
                next_id = tmp.Select(x => x.Id).Max() + 1;

            foreach (var c in categories)
            {
                c.Id = next_id;
                next_id += 1;
            }

            var categoriesDb = categories.Select(CategoryConverter.ConvertToDbModel);
            await _categoriesCollection.InsertManyAsync(categoriesDb);
        }


        public async Task<Category?> GetByIdAsync(int categoryId)
        {
            var category = (await _categoriesCollection.FindAsync(c => c.Id == categoryId)).FirstOrDefault();
            return category != null ? CategoryConverter.ConvertFromDbModel(category) : null;
        }


        public async Task<List<Category>> GetRangeByProjectIdAsync(int projectId)
        {
            return (await _categoriesCollection.FindAsync(u => u.ProjectId == projectId)).ToList()
            .Select(CategoryConverter.ConvertFromDbModel)
            .ToList();
        }
    }
}

