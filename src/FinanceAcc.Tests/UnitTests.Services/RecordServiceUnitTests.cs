using System;
using System.Linq;
using System.Linq.Expressions;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.IRepository;
using Services.IService;
using Services.Models;
using Services.Services;
using Moq;
using Record = Services.Models.Record;
using Services.Models.Enums;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace FinanceAcc.Tests.UnitTests.Services
{
	public class RecordServiceUnitTests
	{
        private readonly IRecordService _recordService;
        private readonly Mock<IRecordRepository> _mockRecordRepository = new();
        private readonly Mock<ICategoryRepository> _mockCategoryRepository = new();
        private readonly Mock<IProjectMemberRepository> _mockProjectMemberRepository = new();
        private readonly Mock<IAimRepository> _mockAimRepository = new();
        private readonly Mock<ILogger<RecordService>> _mockLogger = new();

        private List<ProjectMember> _members;
        private List<Category> _categories;
        private List<Record> _records;


        public RecordServiceUnitTests()
		{
            _recordService = new RecordService(_mockRecordRepository.Object, _mockCategoryRepository.Object, _mockProjectMemberRepository.Object, _mockAimRepository.Object, _mockLogger.Object);
            _members = InitListOfMembers();
            _categories = InitListOfCategories();
            _records = InitListOfRecords();
        }


        [Fact]
        public async void AddRecordOkTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();
            List<Record> records = CreateListOfRecords();

            var record = new Record(Guid.NewGuid(), members[2].UserId, members[0].ProjectId, categories[1].Id, -200, "", new DateOnly(2023, 4, 7));

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(record.UserId, record.ProjectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == record.ProjectId && m.UserId == record.UserId)!);
            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(record.CategoryId)).ReturnsAsync(categories.Find(c =>
                    c.Id == record.CategoryId)!);
            _mockRecordRepository.Setup(repo => repo.AddAsync(record)).Callback((Record r) => records.Add(r));

            await _recordService.AddRecordAsync(record);
            var actualRecord = records.Last();

            Assert.Equal(actualRecord, record);
        }


        [Fact]
        public async void AddRecordUserNotInvitedTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();

            var record = new Record(Guid.NewGuid(), members[1].UserId, members[0].ProjectId, categories[1].Id, -200, "", new DateOnly(2023, 4, 7));

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(record.UserId, record.ProjectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == record.ProjectId && m.UserId == record.UserId)!);

            async Task result() => await _recordService.AddRecordAsync(record);

            await Assert.ThrowsAsync<UserNotInvitedToProjectException>(result);
        }


        [Fact]
        public async void AddRecordCategoryNotFoundTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();

            var record = new Record(Guid.NewGuid(), members[2].UserId, members[0].ProjectId, Guid.NewGuid(), -200, "", new DateOnly(2023, 4, 7));

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(record.UserId, record.ProjectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == record.ProjectId && m.UserId == record.UserId)!);
            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(record.CategoryId)).ReturnsAsync(categories.Find(c =>
                    c.Id == record.CategoryId)!);

            async Task result() => await _recordService.AddRecordAsync(record);

            await Assert.ThrowsAsync<CategoryNotFoundException>(result);
        }


        [Fact]
        public async void GetRecordsByProjectIdOkTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();
            List<Record> records = CreateListOfRecords();

            var projectId = members[0].ProjectId;
            Guid? categoryId = null;


            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));
            //_mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId ?? Guid.NewGuid()).ReturnsAsync(categories.Find(c =>
            //        c.Id == categoryId)!);
            _mockRecordRepository.Setup(repo => repo.GetByProjectIdAsync(projectId))
                    .ReturnsAsync(records.FindAll(t => t.ProjectId == projectId));

            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecords = records;

            Assert.Equal(expectedRecords, actualRecords);
        }


        [Fact]
        public async void GetRecordsByCategoryIdOkTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();
            List<Record> records = CreateListOfRecords();

            var projectId = members[0].ProjectId;
            Guid categoryId = categories[2].Id;


            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));
            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId)).ReturnsAsync(categories.Find(c =>
                    c.Id == categoryId)!);
            _mockRecordRepository.Setup(repo => repo.GetByCategoryIdAsync(categoryId))
                    .ReturnsAsync(records.FindAll(t => t.CategoryId == categoryId));

            var actualRecords = await _recordService.GetRecordsAsync(projectId, categoryId);
            var expectedRecords = records.GetRange(0, 1);

            Assert.Equal(expectedRecords, actualRecords);
        }


        [Fact]
        public async void GetRecordsProjectNotFoundTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = Guid.NewGuid();
            

            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));

            async Task result() => await _recordService.GetRecordsAsync(projectId, null);

            await Assert.ThrowsAsync<ProjectNotFoundException>(result);
        }


        [Fact]
        public async void GetRecordsCategoryNotFoundTest()
        {
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Category> categories = CreateListOfCategories();

            var projectId = members[0].ProjectId;
            Guid categoryId = Guid.NewGuid();


            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));
            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId)).ReturnsAsync(categories.Find(c =>
                    c.Id == categoryId)!);

            async Task result() => await _recordService.GetRecordsAsync(projectId, categoryId);

            await Assert.ThrowsAsync<CategoryNotFoundException>(result);
        }


        [Fact]
        public async void RemoveRecordOkTest()
        {
            List<Record> records = CreateListOfRecords();

            var recordId = records[3].Id;

            _mockRecordRepository.Setup(repo => repo.GetByIdAsync(recordId)).ReturnsAsync(records.Find(c =>
                    c.Id == recordId)!);
            _mockRecordRepository.Setup(repo => repo.RemoveAsync(recordId)).Callback((Guid recordId) =>
                    records.RemoveAll(r => r.Id == recordId));

            await _recordService.RemoveRecordAsync(recordId);
            var doesRecordExist = records.Find(r => r.Id == recordId);

            Assert.Null(doesRecordExist);
        }


        [Fact]
        public async void RemoveRecordNotFoundTest()
        {
            List<Record> records = CreateListOfRecords();

            var recordId = Guid.NewGuid();

            _mockRecordRepository.Setup(repo => repo.GetByIdAsync(recordId)).ReturnsAsync(records.Find(c =>
                    c.Id == recordId)!);

            async Task result() => await _recordService.RemoveRecordAsync(recordId);

            await Assert.ThrowsAsync<RecordNotFoundException>(result);
        }




        public List<ProjectMember> InitListOfMembers()
        {
            var userId1 = Guid.NewGuid();
            var userId2 = Guid.NewGuid();
            var userId3 = Guid.NewGuid();

            var projectId1 = Guid.NewGuid();
            var projectId2 = Guid.NewGuid();
            return new List<ProjectMember>()
            {
                new ProjectMember(userId1, projectId1, MemberStatus.Admin),
                new ProjectMember(userId2, projectId2, MemberStatus.Admin),
                new ProjectMember(userId3, projectId1, MemberStatus.Member),
                new ProjectMember(userId1, projectId2, MemberStatus.Member),
                new ProjectMember(userId3, projectId2, MemberStatus.Invited)
            };
        }


        public List<ProjectMember> CreateListOfProjectMembers()
        {
            return _members;

        }



        public List<Category> InitListOfCategories()
        {
            var members = CreateListOfProjectMembers();
            return new List<Category>()
            {
                new Category(Guid.NewGuid(), members[0].ProjectId, "Food"),
                new Category(Guid.NewGuid(), members[0].ProjectId, "Apartment"),
                new Category(Guid.NewGuid(), members[0].ProjectId, "Education"),
                new Category(Guid.NewGuid(), members[0].ProjectId, "Travel"),
                new Category(Guid.NewGuid(), members[0].ProjectId, "Leisure"),
                new Category(Guid.NewGuid(), members[1].ProjectId, "Food"),
                new Category(Guid.NewGuid(), members[1].ProjectId, "Apartment"),
                new Category(Guid.NewGuid(), members[1].ProjectId, "Education"),
                new Category(Guid.NewGuid(), members[1].ProjectId, "Travel"),
                new Category(Guid.NewGuid(), members[1].ProjectId, "Leisure")
            };

        }

        public List<Category> CreateListOfCategories()
        {
            return _categories;
        }



        public List<Record> InitListOfRecords()
        {
            var members = CreateListOfProjectMembers();
            var categories = CreateListOfCategories();

            return new List<Record>()
            {
                new Record(Guid.NewGuid(), members[0].UserId, categories[2].ProjectId, categories[2].Id, -500, "Textbook", DateOnly.FromDateTime(DateTime.Today).AddDays(-150)),
                new Record(Guid.NewGuid(), members[2].UserId, categories[0].ProjectId, categories[0].Id, -500, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-200)),
                new Record(Guid.NewGuid(), members[2].UserId, categories[3].ProjectId, categories[3].Id, -1000, "Bus", DateOnly.FromDateTime(DateTime.Today).AddDays(-380)),
                new Record(Guid.NewGuid(), members[0].UserId, categories[4].ProjectId, categories[4].Id, -1000, null, DateOnly.FromDateTime(DateTime.Today).AddDays(-400)),
            };

        }

        public List<Record> CreateListOfRecords()
        {
            return _records;

        }
    }
}

