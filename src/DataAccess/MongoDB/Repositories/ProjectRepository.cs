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


        public async Task<int> AddAsync(Project entity)
        {
            var next_id = 1;
            var tmp = _projectsCollection.Find(_ => true).ToList();
            if (tmp.Count > 0)
                next_id = tmp.Select(x => x.Id).Max() + 1;


            var projectDb = ProjectConverter.ConvertToDbModel(entity);
            projectDb.Id = next_id;
            await _projectsCollection.InsertOneAsync(projectDb);
            return projectDb.Id;
        }


        public async Task<Project?> GetByIdAsync(int id)
        {
            var project = (await _projectsCollection.FindAsync(p => p.Id == id)).FirstOrDefault();
            return project != null ? ProjectConverter.ConvertFromDbModel(project) : null;
        }


        public async Task RemoveAsync(int id)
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

