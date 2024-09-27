using System;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IRepository;
using Services.IService;
using Services.Models;
using Services.Services;
using Moq;
using Microsoft.Extensions.Logging;

namespace FinanceAcc.Tests.UnitTests.Services
{
	public class CategoryServiceUnitTests
	{
        private readonly ICategoryService _categoryService;
        private readonly Mock<IProjectRepository> _mockProjectRepository = new();
        private readonly Mock<ICategoryRepository> _mockCategoryRepository = new();
        private readonly Mock<ILogger<CategoryService>> _mockLogger = new();

        private List<Project> _projects;
        private List<Category> _categories;

        public CategoryServiceUnitTests()
		{
			_categoryService = new CategoryService(_mockCategoryRepository.Object, _mockProjectRepository.Object, _mockLogger.Object);
            _projects = InitListOfProjects();
            _categories = InitListOfCategories();
        }


        [Fact]
        public async void GetCategoriesByProjectIdOkTest()
        {
            List<Project> projects = CreateListOfProjects();
            List<Category> categories = CreateListOfCategories();

            var projectId = projects[1].Id;

            _mockCategoryRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(categories.FindAll(u => u.ProjectId == projectId)!);
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            var actualCategories = await _categoryService.GetCategoriesByProjectIdAsync(projectId);
            var expectedCategories = categories.GetRange(5, 5);

            Assert.Equal(expectedCategories, actualCategories);
        }


        [Fact]
        public async void GetCategoriesByProjectIdNotFoundTest()
        {
            List<Project> projects = CreateListOfProjects();

            var projectId = Guid.NewGuid();

            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            async Task Result() => await _categoryService.GetCategoriesByProjectIdAsync(projectId);

            await Assert.ThrowsAsync<ProjectNotFoundException>(Result);
        }


        [Fact]
        public async void GetCategoriesByProjectEmptyTest()
        {
            List<Project> projects = CreateListOfProjects();
            List<Category> categories = CreateListOfCategories();

            var projectId = projects[2].Id;

            _mockCategoryRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(categories.FindAll(u => u.ProjectId == projectId)!);
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            var actualCategories = await _categoryService.GetCategoriesByProjectIdAsync(projectId);

            Assert.Empty(actualCategories);
        }


        [Fact]
        public async void AddCategoriesToProjectOkTest()
        {
            List<Project> projects = CreateListOfProjects();
            List<Category> categories = CreateListOfCategories();

            var projectId = projects[2].Id;

            _mockCategoryRepository.Setup(repo => repo.AddRangeAsync(It.IsAny<List<Category>>())).Callback((List<Category> c) => categories.AddRange(c));
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            await _categoryService.AddCategoriesToProjectAsync(projectId);
            var actualCategories = categories.FindAll(c => c.ProjectId == projectId);

            Assert.Equal(5, actualCategories.Count);
        }


        [Fact]
        public async void AddCategoriesToProjectNotFoundTest()
        {
            List<Project> projects = CreateListOfProjects();

            var projectId = Guid.NewGuid();

            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            async Task Result() => await _categoryService.GetCategoriesByProjectIdAsync(projectId);

            await Assert.ThrowsAsync<ProjectNotFoundException>(Result);
        }


        public List<Project> InitListOfProjects()
        {
            return new List<Project>()
            {
                new Project(Guid.NewGuid(), "Goblin"),
                new Project(Guid.NewGuid(), "Flower"),
                new Project(Guid.NewGuid(), "China")
            };

        }

        public List<Project> CreateListOfProjects()
        {
            return _projects;

        }


        public List<Category> InitListOfCategories()
        {
            var projects = CreateListOfProjects();
            return new List<Category>()
            {
                new Category(Guid.NewGuid(), projects[0].Id, "Food"),
                new Category(Guid.NewGuid(), projects[0].Id, "Apartment"),
                new Category(Guid.NewGuid(), projects[0].Id, "Education"),
                new Category(Guid.NewGuid(), projects[0].Id, "Travel"),
                new Category(Guid.NewGuid(), projects[0].Id, "Leisure"),
                new Category(Guid.NewGuid(), projects[1].Id, "Food"),
                new Category(Guid.NewGuid(), projects[1].Id, "Apartment"),
                new Category(Guid.NewGuid(), projects[1].Id, "Education"),
                new Category(Guid.NewGuid(), projects[1].Id, "Travel"),
                new Category(Guid.NewGuid(), projects[1].Id, "Leisure")
            };

        }

        public List<Category> CreateListOfCategories()
        {
            return _categories;

        }
    }
}

