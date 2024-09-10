using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Repository
{
	public class ProjectRepository: IProjectRepository
	{
        private readonly ApplicationContext _context;
        public ProjectRepository(ApplicationContext context)
		{
            _context = context;
        }


        public async Task AddAsync(Project entity)
        {
            var projectDb = ProjectConverter.ConvertToDbModel(entity);
            await _context.Projects.AddAsync(projectDb);
            await _context.SaveChangesAsync();
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            var project = await _context.Projects.FirstAsync(u => u.Id == id);
            return ProjectConverter.ConvertFromDbModel(project);
        }

        public async Task RemoveAsync(int id)
        {
            var project = await _context.Projects.FirstAsync(u => u.Id == id);
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project entity)
        {
            var project = await _context.Projects.FirstAsync(u => u.Id == entity.Id);

            project.Name = entity.Name;

            await _context.SaveChangesAsync();
        }
    }
}

