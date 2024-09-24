using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.Postgresql.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using Services.Models;
using Services.Models.Enums;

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


        public async Task InsertMoqUsers()
        {
            var users = new List<User>()
            {
                new User(1, "ladybird", "redautumn", UserLevel.Free),
                new User(2, "cherry", "blood", UserLevel.Gold),
                new User(3, "nastyrat", "gypsy", UserLevel.Silver),
                new User(4, "anorien", "12345", UserLevel.Gold)
            };

            users.ForEach(u => u.SetPassword(u.PasswordHash ?? ""));
            var usersDb = users.Select(UserConverter.ConvertToDbModel);

            _context.Users.AddRange(usersDb);
            await _context.SaveChangesAsync();
        }


        public async Task InsertMoqProjects()
        {
            var projects =  new List<ProjectDbModel>()
            {
                new ProjectDbModel(1, "Goblin"),
                new ProjectDbModel(2, "vendetta"),
                new ProjectDbModel(3, "humus"),
                new ProjectDbModel(10, "victor"),
                new ProjectDbModel(11, "hulio")
            };

            _context.Projects.AddRange(projects);
            await _context.SaveChangesAsync();
        }


        public async Task InsertMoqProjectMembers()
        {
            var members =  new List<ProjectMemberDbModel>()
            {
                new ProjectMemberDbModel(1, 1, MemberStatus.Admin),
                new ProjectMemberDbModel(1, 2, MemberStatus.Member),
                new ProjectMemberDbModel(2, 2, MemberStatus.Admin),
                new ProjectMemberDbModel(2, 3, MemberStatus.Member),
                new ProjectMemberDbModel(3, 1, MemberStatus.Member),
                new ProjectMemberDbModel(3, 3, MemberStatus.Admin),
                new ProjectMemberDbModel(3, 2, MemberStatus.Invited),
                new ProjectMemberDbModel(1, 3, MemberStatus.Member),
                new ProjectMemberDbModel(1, 10, MemberStatus.Member),
                new ProjectMemberDbModel(1, 11, MemberStatus.Invited)
            };

            _context.ProjectMembers.AddRange(members);
            await _context.SaveChangesAsync();
        }


        public async Task InsertMoqCategories()
        {
            var categories =  new List<CategoryDbModel>()
            {
                new CategoryDbModel(1, 1, "Food"),
                new CategoryDbModel(2, 1, "Apartment"),
                new CategoryDbModel(3, 1, "Education"),
                new CategoryDbModel(4, 1, "Travel"),
                new CategoryDbModel(5, 1, "Leisure"),
                new CategoryDbModel(6, 2, "Food"),
                new CategoryDbModel(7, 2, "Apartment"),
                new CategoryDbModel(8, 2, "Education"),
                new CategoryDbModel(9, 2, "Travel"),
                new CategoryDbModel(10, 2, "Leisure")
            };

            _context.Categories.AddRange(categories);
            await _context.SaveChangesAsync();

        }


        public async Task InsertMoqRecords()
        {
            var records = new List<RecordDbModel>()
            {
                new RecordDbModel(1, 1, 1, 3, -500, "Textbook", DateOnly.FromDateTime(DateTime.Today).AddDays(-150)),
                new RecordDbModel(2, 3, 1, 1, -500, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-200)),
                new RecordDbModel(3, 3, 1, 4, -1000, "Bus", DateOnly.FromDateTime(DateTime.Today).AddDays(-380)),
                new RecordDbModel(4, 1, 1, 5, -1000, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-400)),
            };

            _context.Records.AddRange(records);
            await _context.SaveChangesAsync();

        }
    }
}

