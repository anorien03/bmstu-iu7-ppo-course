using System;
using Services.Models;

namespace Services.IService
{
	public interface IProjectService
	{
        Task<List<ProjectDetailed>> GetProjectsByUserIdAsync(Guid userId);

        Task<List<User>> GetUsersByProjectIdAsync(Guid projectId);

        Task<Guid> CreateProjectAsync(User user, Project project);

        Task DeleteProjectAsync(Guid userId, Guid projectId);

        Task InviteUserAsync(Guid userId, Guid projectId);

        Task AcceptInvitingAsync(User user, Guid projectId);

        Task RefuseInvitingAsync(Guid userId, Guid projectId);

        Task RemoveUserFromProjectAsync(Guid userId, Guid projectId);

        Task<ProjectDetailed> GetByIdAsync(Guid userId, Guid projectId);

        Task<List<UserDetailed>> GetDetailedUsersByProjectIdAsync(Guid projectId);
    }
}

