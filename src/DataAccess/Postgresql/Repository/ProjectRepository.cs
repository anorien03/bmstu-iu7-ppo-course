using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Postgresql.Repository
{
	public class ProjectRepository: IProjectRepository
	{
        private readonly ApplicationContext _context;
        public ProjectRepository(ApplicationContext context)
		{
            _context = context;
        }


        public async Task<int> AddAsync(Project entity)
        {
            var projectDb = ProjectConverter.ConvertToDbModel(entity);
            await _context.Projects.AddAsync(projectDb);
            await _context.SaveChangesAsync();
            return projectDb.Id;
        }


        public async Task<Project?> GetByIdAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            return project != null ? ProjectConverter.ConvertFromDbModel(project) : null;
        }


        public async Task RemoveAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }


        public async Task UpdateAsync(Project entity)
        {
            var project = await _context.Projects.FindAsync(entity.Id);
            if (project != null)
            {
                project.Name = entity.Name;
                await _context.SaveChangesAsync();
            }
        }
    }
}

