using System;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Services.Exceptions.AimServiceExceptions;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.IRepository;
using Services.IService;
using Services.Models;

namespace Services.Services
{
	public class RecordService: IRecordService
	{
        private readonly IRecordRepository _recordRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProjectMemberRepository _projectMemberRepository;
        private readonly IAimRepository _aimRepository;
        private readonly ILogger<RecordService> _logger;

        public RecordService(IRecordRepository recordRepository, ICategoryRepository categoryRepository, IProjectMemberRepository projectMemberRepository, IAimRepository aimRepository, ILogger<RecordService> logger)
		{
            _recordRepository = recordRepository ?? throw new ArgumentNullException();
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException();
            _projectMemberRepository = projectMemberRepository ?? throw new ArgumentNullException();
            _aimRepository = aimRepository;
            _logger = logger;
        }


        public async Task AddRecordAsync(Record record)
        {
            if (await _projectMemberRepository.GetByIdAsync(record.UserId, record.ProjectId) == null)
            {
                _logger.LogInformation($"Project member with User id {record.UserId} and Project id {record.ProjectId} was not found");
                throw new UserNotInvitedToProjectException("User cannot create record in project");
            }
            var category = await _categoryRepository.GetByIdAsync(record.CategoryId);
            if (category == null || category.ProjectId != record.ProjectId)
            {
                _logger.LogInformation($"Category with id {record.CategoryId} was not found in project with id {record.ProjectId}");
                throw new CategoryNotFoundException("Category not found in project");
            }

            if (record.Date > DateOnly.FromDateTime(DateTime.Today))
            {
                _logger.LogInformation($"Invalid date: later than current date");
                throw new InvalidDateException("You cannot use date later than today");
            }

            if (await CheckAimLimitReachedAsync(record))
            {
                _logger.LogInformation($"Couldn't add record: required aim limit has reached");
                throw new RequiredAimLimitReachedException($"Couldn't add record: required aim limit has reached");
            }


            await _recordRepository.AddAsync(record);
            _logger.LogInformation($"Record with id {record.Id} was added");
        }


        public async Task<List<Record>> GetRecordsAsync(Guid projectId, Guid? categoryId)
        {
            if ((await _projectMemberRepository.GetRangeByProjectIdAsync(projectId)).Count == 0)
            {
                _logger.LogInformation($"Project with id {projectId} doesn't contain any project members");
                throw new ProjectNotFoundException("Project not found");
            }
            if (categoryId != null)
            {
                var category = await _categoryRepository.GetByIdAsync(categoryId ?? Guid.NewGuid());
                if (category == null || category.ProjectId != projectId)
                {
                    _logger.LogInformation($"Category with id {categoryId} was not found in project with Id {projectId}");
                    throw new CategoryNotFoundException("Category not found in project");
                }
            }

            if (categoryId == null)
            {
                return await _recordRepository.GetByProjectIdAsync(projectId);
            }
            return await _recordRepository.GetByCategoryIdAsync(categoryId ?? Guid.NewGuid());
        }


        public async Task RemoveRecordAsync(Guid recordId)
        {
            if (await _recordRepository.GetByIdAsync(recordId) == null)
            {
                _logger.LogInformation($"Record with id {recordId} not found");
                throw new RecordNotFoundException($"Record with id {recordId} not found");
            }

            await _recordRepository.RemoveAsync(recordId);
        }



        private async Task<bool> CheckAimLimitReachedAsync(Record record)
        {
            var aims = await _aimRepository.GetByProjectIdAsync(record.ProjectId);

            foreach (var aim in aims)
            {
                aim.Total = await _recordRepository.CountAimTotalSumAsync(aim);
                if (aim.IsRequired && record.Date >= aim.Start && record.Date <= aim.End && aim.Total + record.Sum > aim.Limit)
                    return true;
            }
            return false;
        }
    }
}

