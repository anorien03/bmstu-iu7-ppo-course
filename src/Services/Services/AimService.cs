using System;
using Microsoft.Extensions.Logging;
using Services.Exceptions.AimServiceExceptions;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.IRepository;
using Services.Models;
using Services.IService;

namespace Services.Services
{
	public class AimService: IAimService
	{
		private readonly IAimRepository _aimRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IRecordRepository _recordRepository;
        private readonly ILogger<AimService> _logger;

		public AimService(IAimRepository aimRepository, IProjectRepository projectRepository, IRecordRepository recordRepository, ILogger<AimService> logger)
		{
			_aimRepository = aimRepository;
            _projectRepository = projectRepository;
			_logger = logger;
            _recordRepository = recordRepository;
		}


        public async Task AddAimAsync(Aim aim)
        {
            var project = await _projectRepository.GetByIdAsync(aim.ProjectId);
            if (project == null)
            {
                _logger.LogInformation($"Project with id {aim.ProjectId} not found");
                throw new ProjectNotFoundException("Project not found");
            }

            if (aim.End.DayNumber - aim.Start.DayNumber <= 0)
            {
                _logger.LogInformation($"Incorrect period of time");
                throw new InvalidDateException("Incorrect period of time");
            }

            if (aim.Limit <= 0)
            {
                _logger.LogInformation($"Limit can't be negative or zero");
                throw new InvalidDataException("Limit can't be negative or zero");
            }

            await _aimRepository.AddAsync(aim);
            _logger.LogInformation($"Aim with id {aim.Id} was added");
        }


        public async Task RemoveAimAsync(Guid aimId)
        {
            if (await _aimRepository.GetByIdAsync(aimId) == null)
            {
                _logger.LogInformation($"Aim with id {aimId} not found");
                throw new AimNotFoundException($"Aim with id {aimId} not found");
            }

            await _aimRepository.RemoveAsync(aimId);
        }


        public async Task<List<Aim>> GetAimsByProjectIdAsync(Guid projectId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException("Project not found");
            }

            var aims = await _aimRepository.GetByProjectIdAsync(projectId);

            foreach (var aim in aims)
            {
                aim.Total = await _recordRepository.CountAimTotalSumAsync(aim);
            }

            return aims;
        }


    }
}

