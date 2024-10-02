using System;
using Services.IService;
using Services.Models;
using Services.IRepository;
using Services.Models.UserLevelLimits;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.AuthServiceExeptions;
using Services.Models.Enums;
using Microsoft.Extensions.Logging;

namespace Services.Services
{
	public class ProjectService: IProjectService
	{
		private readonly IProjectRepository _projectRepository;
        private readonly IProjectMemberRepository _projectMemberRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(IProjectRepository projectRepository, IProjectMemberRepository projectMemberRepository, IUserRepository userRepository, ILogger<ProjectService> logger)
		{
			_projectRepository = projectRepository ?? throw new ArgumentNullException();
            _projectMemberRepository = projectMemberRepository ?? throw new ArgumentNullException();
            _userRepository = userRepository ?? throw new ArgumentNullException();
            _logger = logger;
        }


        private async Task<bool> CheckUserLimit(User user, MemberStatus status)
        {
            var limit = UserLevelLimit.getLimit(user.Level, status);

            if (limit == null)
            {
                return true;
            }

            var userProjectsCount = await _projectMemberRepository.CountProjectsAsync(user.Id, status);
            return userProjectsCount < limit;
        }


        public async Task<Guid> CreateProjectAsync(User user, Project project)
        {
            if (!await CheckUserLimit(user, MemberStatus.Admin))
            {
                _logger.LogInformation($"User with id {user.Id} reached the limit of owning projects");
                throw new UserLevelLimitReachedException("User reached the limit of owning projects");
            }

            await _projectRepository.AddAsync(project);

            var newMember = new ProjectMember(user.Id, project.Id, MemberStatus.Admin);
            await _projectMemberRepository.AddAsync(newMember);

            _logger.LogInformation($"Project with id {project.Id} was created");
            return project.Id;
        }


        public async Task DeleteProjectAsync(Guid userId, Guid projectId)
        {
            var member = await _projectMemberRepository.GetByIdAsync(userId, projectId);
            if (member == null)
            {
                _logger.LogInformation($"Project member with User id {userId} and Project id {projectId} was not found");
                throw new UserNotInvitedToProjectException("User isn't member of project");
            }

            if (member.Status != MemberStatus.Admin)
            {
                _logger.LogInformation($"Project with id {projectId} can't be deleted by non admin user with id {userId}");
                throw new AccessDeniedException("User isn't allowed to delete the project.");
            }

            await _projectMemberRepository.RemoveRangeByProjectIdAsync(projectId);
            await _projectRepository.RemoveAsync(projectId);
            _logger.LogInformation($"Project with id {projectId} has been deleted");
        }


        public async Task<List<ProjectDetailed>> GetProjectsByUserIdAsync(Guid userId)
        {
            if (await _userRepository.GetByIdAsync(userId) == null)
            {
                _logger.LogInformation($"User with id {userId} not found");
                throw new UserNotFoundException($"User with id {userId} not found");
            }

            var projectMembers = await _projectMemberRepository.GetRangeByUserIdAsync(userId);
            var projects = new List<ProjectDetailed>();

            foreach (var m in projectMembers)
            {
                var project = await _projectRepository.GetByIdAsync(m.ProjectId);
                if (project != null)
                {
                    projects.Add(project.ConvertToProjectDetailed(m.Status));
                }
            }

            return projects;
        }

        

        public async Task<List<User>> GetUsersByProjectIdAsync(Guid projectId)
        {
            if(await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            var projectMembers = await _projectMemberRepository.GetRangeByProjectIdAsync(projectId);
            var users = new List<User>();

            foreach (var member in projectMembers)
            {
                if (member.Status != MemberStatus.Invited)
                {
                    var user = await _userRepository.GetByIdAsync(member.UserId);
                    if (user != null)
                        users.Add(user);
                }
            }

            return users;
        }


        public async Task<List<UserDetailed>> GetDetailedUsersByProjectIdAsync(Guid projectId)
        {
            if (await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            var projectMembers = await _projectMemberRepository.GetRangeByProjectIdAsync(projectId);
            var users = new List<UserDetailed>();

            foreach (var member in projectMembers)
            {
                var user = await _userRepository.GetByIdAsync(member.UserId);
                if (user != null)
                   users.Add(user.ConvertToUserDetailed(member.Status));
            }

            return users;
        }


        public async Task InviteUserAsync(Guid userId, Guid projectId)
        {
            if (await _userRepository.GetByIdAsync(userId) == null)
            {
                _logger.LogInformation($"User with id {userId} not found");
                throw new UserNotFoundException($"User with id {userId} not found");
            }
            if (await _projectRepository.GetByIdAsync(projectId) == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            if (await _projectMemberRepository.GetByIdAsync(userId, projectId) != null)
            {
                _logger.LogInformation($"User with id {userId} has already been invited to project with id {projectId}");
                throw new UserAlreadyInvitedException($"User has already been invited.");
            }

            var newMember = new ProjectMember(userId, projectId, MemberStatus.Invited);
            await _projectMemberRepository.AddAsync(newMember);
            _logger.LogInformation($"User with id {userId} has been invited to project with id {projectId}");
        }


        public async Task AcceptInvitingAsync(User user, Guid projectId)
        {
            var member = await _projectMemberRepository.GetByIdAsync(user.Id, projectId);
            if (member == null)
            {
                _logger.LogInformation($"Project member with User id {user.Id} and Project id {projectId} was not found");
                throw new UserNotInvitedToProjectException("User hasn't been invited to project");
            }

            if (member.Status != MemberStatus.Invited)
            {
                _logger.LogInformation($"User with id {user.Id} has already joined project with id {projectId}");
                throw new UserHasAlreadyJoinedException("User has already joined the project");
            }

            if (!await CheckUserLimit(user, MemberStatus.Member))
            {
                _logger.LogInformation($"User with id {user.Id} has reached the limit of sharing projects");
                throw new UserLevelLimitReachedException("User reached the limit of sharing projects");
            }

            member.Status = MemberStatus.Member;
            await _projectMemberRepository.UpdateAsync(member);
        }


        public async Task RefuseInvitingAsync(Guid userId, Guid projectId)
        {
            var member = await _projectMemberRepository.GetByIdAsync(userId, projectId);
            if (member == null)
            {
                _logger.LogInformation($"Project member with User id {userId} and Project id {projectId} was not found");
                throw new UserNotInvitedToProjectException("User hasn't been invited to project.");
            }

            if (member.Status != MemberStatus.Invited)
            {
                _logger.LogInformation($"User with id {userId} has already joined the project with id {projectId}");
                throw new UserHasAlreadyJoinedException("User has already accepted the invitation.");
            }

            await _projectMemberRepository.RemoveAsync(userId, projectId);
        }


        public async Task RemoveUserFromProjectAsync(Guid userId, Guid projectId)
        {
            var member = await _projectMemberRepository.GetByIdAsync(userId, projectId);
            if (member == null)
            {
                _logger.LogInformation($"Project member with User id {userId} and Project id {projectId} was not found");
                throw new UserNotInvitedToProjectException("User isn't member of the project.");
            }

            if (member.Status == MemberStatus.Admin)
            {
                _logger.LogInformation($"Admin user with id {userId} can't be removed from project with id {projectId}");
                throw new UnableRemoveAdminException("Unable to remove admin from the project");
            }

            await _projectMemberRepository.RemoveAsync(userId, projectId);
        }

        public async Task<ProjectDetailed> GetByIdAsync(Guid userId, Guid projectId)
        {
            var member = await _projectMemberRepository.GetByIdAsync(userId, projectId);
            if (member == null)
            {
                _logger.LogInformation($"Project member with User id {userId} and Project id {projectId} was not found");
                throw new UserNotInvitedToProjectException("User isn't member of the project.");
            }
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogInformation($"Project with id {projectId} not found");
                throw new ProjectNotFoundException($"Project with id {projectId} not found");
            }

            return new ProjectDetailed(project.Id, project.Name, member.Status);
        }

    }
}

