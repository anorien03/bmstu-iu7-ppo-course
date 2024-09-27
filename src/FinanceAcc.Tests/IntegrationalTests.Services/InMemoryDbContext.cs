using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using PostgresqlDataAccess.Repository;
using Services.Models;
using Services.Models.Enums;
using Record = Services.Models.Record;

namespace FinanceAcc.Tests.IntegrationalTests.Services
{
	public class InMemoryDbContext
	{
        public ApplicationContext _context { get; }
        private readonly string _connectionString;

        public UserRepository _userRepository { get; }
        public ProjectRepository _projectRepository { get; }
        public ProjectMemberRepository _projectMemberRepository { get; }
        public CategoryRepository _categoryRepository { get; }
        public RecordRepository _recordRepository { get; }


        public InMemoryDbContext(string serviceName)
		{
            _connectionString = "FinanceAccTes" + serviceName;
            var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(_connectionString).Options;

            _context = new ApplicationContext(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();


            _userRepository = new UserRepository(_context);
            _projectRepository = new ProjectRepository(_context);
            _projectMemberRepository = new ProjectMemberRepository(_context);
            _categoryRepository = new CategoryRepository(_context);
            _recordRepository = new RecordRepository(_context);

        }


        public async Task<List<User>> InsertMoqUsers()
        {
            var users = new List<User>()
            {
                new User(Guid.NewGuid(), "ladybird", "redautumn", UserLevel.Free),
                new User(Guid.NewGuid(), "cherry", "blood", UserLevel.Gold),
                new User(Guid.NewGuid(), "nastyrat", "gypsy", UserLevel.Silver),
                new User(Guid.NewGuid(), "anorien", "12345", UserLevel.Gold)
            };

            users.ForEach(u => u.SetPassword(u.PasswordHash ?? ""));
            var usersDb = users.Select(UserConverter.ConvertToDbModel);

            _context.Users.AddRange(usersDb);
            await _context.SaveChangesAsync();

            return users;
        }


        public async Task<List<Project>> InsertMoqProjects()
        {
            var projects =  new List<Project>()
            {
                new Project(Guid.NewGuid(), "Goblin"),
                new Project(Guid.NewGuid(), "vendetta"),
                new Project(Guid.NewGuid(), "humus"),
                new Project(Guid.NewGuid(), "victor"),
                new Project(Guid.NewGuid(), "hulio")
            };

            var projectsDb = projects.Select(ProjectConverter.ConvertToDbModel);
            _context.Projects.AddRange(projectsDb);
            await _context.SaveChangesAsync();
            return projects;
        }


        public async Task<List<ProjectMember>> InsertMoqProjectMembers(List<User> users, List<Project> projects)
        {
            var members =  new List<ProjectMember>()
            {
                new ProjectMember(users[0].Id, projects[0].Id, MemberStatus.Admin),
                new ProjectMember(users[0].Id, projects[1].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[1].Id, MemberStatus.Admin),
                new ProjectMember(users[0].Id, projects[2].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[0].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[2].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[1].Id, MemberStatus.Invited),
                new ProjectMember(users[0].Id, projects[3].Id, MemberStatus.Member),
                new ProjectMember(users[0].Id, projects[4].Id, MemberStatus.Invited)
            };

            var membersDb = members.Select(ProjectMemberConverter.ConvertToDbModel);
            _context.ProjectMembers.AddRange(membersDb);
            await _context.SaveChangesAsync();
            return members;
        }


        public async Task<List<Category>> InsertMoqCategories(List<Project> projects)
        {
            var categories =  new List<Category>()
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

            var categoriesDb = categories.Select(CategoryConverter.ConvertToDbModel);
            _context.Categories.AddRange(categoriesDb);
            await _context.SaveChangesAsync();
            return categories;

        }


        public async Task<List<Record>> InsertMoqRecords(List<User> users, List<Category> categories)
        {
            var records = new List<Record>()
            {
                new Record(Guid.NewGuid(), users[0].Id, categories[2].ProjectId, categories[2].Id, -500, "Textbook", DateOnly.FromDateTime(DateTime.Today).AddDays(-150)),
                new Record(Guid.NewGuid(), users[2].Id, categories[0].ProjectId, categories[0].Id, -500, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-200)),
                new Record(Guid.NewGuid(), users[2].Id, categories[3].ProjectId, categories[3].Id, -1000, "Bus", DateOnly.FromDateTime(DateTime.Today).AddDays(-380)),
                new Record(Guid.NewGuid(), users[0].Id, categories[4].ProjectId, categories[4].Id, -1000, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-400)),
            };

            var recordsDb = records.Select(RecordConverter.ConvertToDbModel);
            _context.Records.AddRange(recordsDb);
            await _context.SaveChangesAsync();
            return records;

        }
    }
}

