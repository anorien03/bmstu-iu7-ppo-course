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
            await _context.InsertMoqProjectMembers();
            await _context.InsertMoqCategories();
            await _context.InsertMoqRecords();

            var record = new Record(3, 1, 2, -200, "", new DateOnly(2023, 4, 7));

            await _recordService.AddRecordAsync(record);
            var newRecord = await _context._context.Records.FindAsync(5);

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
            await _context.InsertMoqProjectMembers();
            await _context.InsertMoqCategories();
            await _context.InsertMoqRecords();

            var projectId = 1;
            int? categoryId = null;


            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecords = _context._context.Records.ToList();

            Assert.Equal(actualRecords.Count(), expectedRecords.Count());
        }


        [Fact]
        public async void GetRecordsByCategoryIdOkTest()
        {
            await _context.InsertMoqProjectMembers();
            await _context.InsertMoqCategories();
            await _context.InsertMoqRecords();

            var projectId = 1;
            int? categoryId = 3;

            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecord = new Record(1, 1, 1, 3, -500, "Textbook", DateOnly.FromDateTime(DateTime.Today).AddDays(-150));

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
            await _context.InsertMoqRecords();

            var recordId = 4;

            await _recordService.RemoveRecordAsync(recordId);
            var doesRecordExist = await _context._context.Records.FindAsync(recordId);

            Assert.Null(doesRecordExist);
        }
    }
}

