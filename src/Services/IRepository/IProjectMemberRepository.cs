using System;
using System.Linq.Expressions;
using Services.Models;
using Services.Models.Enums;

namespace Services.IRepository
{
	public interface IProjectMemberRepository
    {
        Task AddAsync(ProjectMember member);

        Task UpdateAsync(ProjectMember member);

        Task RemoveAsync(Guid userId, Guid projectId);

        Task RemoveRangeByProjectIdAsync(Guid projectId);


        Task<List<ProjectMember>> GetRangeByUserIdAsync(Guid userId);

        Task<List<ProjectMember>> GetRangeByProjectIdAsync(Guid projectId);

        Task<int> CountProjectsAsync(Guid userId, MemberStatus status);

        Task<ProjectMember?> GetByIdAsync(Guid userId, Guid projectId);
    }
}

