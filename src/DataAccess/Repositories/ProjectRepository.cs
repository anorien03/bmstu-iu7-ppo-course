using System;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.MongoDB.DatabaseContext;
using MongoDB.Driver;
using Services.IRepository;
using Services.Models;

namespace DataAccess.MongoDB.Repositories
{
	public class ProjectRepository: IProjectRepository
	{
        private readonly MongoContext _context;
        private readonly IMongoCollection<ProjectDbModel> _projectsCollection;

        public ProjectRepository(MongoContext context)
        {
            _context = context;
            _projectsCollection = _context.GetProjectsCollection();
        }


        public async Task AddAsync(Project entity)
        {
            var projectDb = ProjectConverter.ConvertToDbModel(entity);
            await _projectsCollection.InsertOneAsync(projectDb);
        }


        public async Task<Project?> GetByIdAsync(Guid id)
        {
            var project = (await _projectsCollection.FindAsync(p => p.Id == id)).FirstOrDefault();
            return project != null ? ProjectConverter.ConvertFromDbModel(project) : null;
        }


        public async Task RemoveAsync(Guid id)
        {
            await _projectsCollection.DeleteOneAsync(p => p.Id == id);
        }


        public async Task UpdateAsync(Project entity)
        {
            var filter = Builders<ProjectDbModel>.Filter.Eq(p => p.Id, entity.Id);
            var update = Builders<ProjectDbModel>.Update
                .Set(u => u.Name, entity.Name);

            await _projectsCollection.UpdateOneAsync(filter, update);
        }
    }
}

