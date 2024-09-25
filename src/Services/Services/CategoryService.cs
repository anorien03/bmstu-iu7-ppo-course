using System;
using Microsoft.Extensions.Logging;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IRepository;
using Services.IService;
using Services.Models;

namespace Services.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<CategoryService> _logger;

        private List<Category> basicCategories = new List<Category>{
            new Category(Guid.NewGuid(),Guid.NewGuid(), "Food"),
            new Category(Guid.NewGuid(),Guid.NewGuid(), "Apartment"),
            new Category(Guid.NewGuid(),Guid.NewGuid(), "Education"),
            new Category(Guid.NewGuid(),Guid.NewGuid(), "Travel"),
            new Category(Guid.NewGuid(),Guid.NewGuid(), "Leisure"),
        };

        public CategoryService(ICategoryRepository categoryRepository, IProjectRepository projectRepository, ILogger<CategoryService> logger)
		{
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException();
            _projectRepository = projectRepository ?? throw new ArgumentNullException();
            _logger = logger;

        }

        public async Task<List<Category>> GetCategoriesByProjectIdAsync(Guid projectId)
        {
            if (await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            return await _categoryRepository.GetRangeByProjectIdAsync(projectId);
        }


        public async Task AddCategoriesToProjectAsync(Guid projectId)
        {
            if (await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            basicCategories.ForEach(c => c.ProjectId = projectId);
            await _categoryRepository.AddRangeAsync(basicCategories);
        }
    }
}

