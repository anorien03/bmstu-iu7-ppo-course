using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;
using Services.Models.Enums;

namespace DataAccess.Repository
{
	public class ProjectMemberRepository: IProjectMemberRepository
	{
        private readonly ApplicationContext _context;
        public ProjectMemberRepository(ApplicationContext context)
		{
            _context = context;
        }


        public async Task AddAsync(ProjectMember member)
        {
            var memberDb = ProjectMemberConverter.ConvertToDbModel(member);
            await _context.ProjectMembers.AddAsync(memberDb);
            await _context.SaveChangesAsync();
        }


        public async Task<int> CountProjectsAsync(int userId, MemberStatus status)
        {
            return (await _context.ProjectMembers.Where(u => u.UserId == userId && u.Status == status).ToListAsync()).Count();
        }


        public async Task<ProjectMember> GetByIdAsync(int userId, int projectId)
        {
            var member = await _context.ProjectMembers.FirstAsync(u => u.UserId == userId && u.ProjectId == projectId);
            return ProjectMemberConverter.ConvertFromDbModel(member);
        }


        public async Task<List<ProjectMember>> GetRangeByProjectIdAsync(int projectId)
        {
            return await _context.ProjectMembers.Where(u => u.ProjectId == projectId)
            .Select(u => ProjectMemberConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }


        public async Task<List<ProjectMember>> GetRangeByUserIdAsync(int userId)
        {
            return await _context.ProjectMembers.Where(u => u.UserId == userId)
            .Select(u => ProjectMemberConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }

        public async Task RemoveAsync(int userId, int projectId)
        {
            var member = await _context.ProjectMembers.FirstAsync(u => u.UserId == userId && u.ProjectId == projectId);
            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProjectMember member)
        {
            var memberDb = await _context.ProjectMembers.FirstAsync(u => u.UserId == member.UserId && u.ProjectId == member.ProjectId);

            memberDb.Status = member.Status;

            await _context.SaveChangesAsync();
        }
    }
}

