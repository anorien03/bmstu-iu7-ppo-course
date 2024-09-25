using System;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.Models;
using System.Linq.Expressions;
using Services.Services;
using Record = Services.Models.Record;
using DataAccess.DbModels;
using Microsoft.Extensions.Logging;
using Moq;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{
	public class RecordServiceIntegrationalTest
	{
        private readonly InMemoryDbContext _context;
        private readonly RecordService _recordService;
        private readonly Mock<ILogger<RecordService>> _mockLogger = new();

        public RecordServiceIntegrationalTest()
        {
            _context = new InMemoryDbContext("ProjectService");
            _recordService = new RecordService(_context._recordRepository, _context._categoryRepository, _context._projectMemberRepository, _mockLogger.Object);
        }


        [Fact]
        public async void AddRecordOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            var members = await _context.InsertMoqProjectMembers(users, projects);
            var categories = await _context.InsertMoqCategories(projects);
            await _context.InsertMoqRecords(users, categories);

            var record = new Record(Guid.NewGuid(), users[2].Id, projects[0].Id, categories[1].Id, -200, "", new DateOnly(2023, 4, 7));

            await _recordService.AddRecordAsync(record);
            var newRecord = await _context._context.Records.FindAsync(record.Id);

            Assert.NotNull(newRecord);
            Assert.Equal(record.Sum, newRecord.Sum);
            Assert.Equal(record.Date, newRecord.Date);
            Assert.Equal(record.Note, newRecord.Note);
            Assert.Equal(record.ProjectId, newRecord.ProjectId);
            Assert.Equal(record.CategoryId, newRecord.CategoryId);
            Assert.Equal(record.UserId, newRecord.UserId);
        }


        [Fact]
        public async void GetRecordsByProjectIdOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            var members = await _context.InsertMoqProjectMembers(users, projects);
            var categories = await _context.InsertMoqCategories(projects);
            await _context.InsertMoqRecords(users, categories);

            var projectId = projects[0].Id;
            Guid? categoryId = null;


            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecords = _context._context.Records.ToList();

            Assert.Equal(actualRecords.Count(), expectedRecords.Count());
        }


        [Fact]
        public async void GetRecordsByCategoryIdOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            var members = await _context.InsertMoqProjectMembers(users, projects);
            var categories = await _context.InsertMoqCategories(projects);
            var records = await _context.InsertMoqRecords(users, categories);

            var projectId = categories[2].ProjectId;
            Guid categoryId = categories[2].Id;

            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecord = records[0];

            Assert.Single(actualRecords);
            Assert.Equal(expectedRecord.Sum, actualRecords.First().Sum);
            Assert.Equal(expectedRecord.Date, actualRecords.First().Date);
            Assert.Equal(expectedRecord.Note, actualRecords.First().Note);
            Assert.Equal(expectedRecord.ProjectId, actualRecords.First().ProjectId);
            Assert.Equal(expectedRecord.CategoryId, actualRecords.First().CategoryId);
            Assert.Equal(expectedRecord.UserId, actualRecords.First().UserId);
        }


        [Fact]
        public async void RemoveRecordOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            var members = await _context.InsertMoqProjectMembers(users, projects);
            var categories = await _context.InsertMoqCategories(projects);
            var records = await _context.InsertMoqRecords(users, categories);

            var recordId = records[0].Id;

            await _recordService.RemoveRecordAsync(recordId);
            var doesRecordExist = await _context._context.Records.FindAsync(recordId);

            Assert.Null(doesRecordExist);
        }
    }
}

