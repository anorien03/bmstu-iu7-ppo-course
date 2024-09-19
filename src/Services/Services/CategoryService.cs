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

        private  List<Category> basicCategories = new List<Category>{
            new Category(0,"Food"),
            new Category(0,"Apartment"),
            new Category(0,"Education"),
            new Category(0,"Travel"),
            new Category(0,"Leisure"),
        };

        public CategoryService(ICategoryRepository categoryRepository, IProjectRepository projectRepository, ILogger<CategoryService> logger)
		{
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException();
            _projectRepository = projectRepository ?? throw new ArgumentNullException();
            _logger = logger;

        }

        public async Task<List<Category>> GetCategoriesByProjectIdAsync(int projectId)
        {
            if (await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            return await _categoryRepository.GetRangeByProjectIdAsync(projectId);
        }


        public async Task AddCategoriesToProjectAsync(int projectId)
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

