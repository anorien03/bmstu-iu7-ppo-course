using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;
using Services.Models.Enums;

namespace PostgresqlDataAccess.Repository
{
    public class ProjectMemberRepository : IProjectMemberRepository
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


        public async Task<int> CountProjectsAsync(Guid userId, MemberStatus status)
        {
            return (await _context.ProjectMembers.Where(u => u.UserId == userId && u.Status == status).ToListAsync()).Count();
        }


        public async Task<ProjectMember?> GetByIdAsync(Guid userId, Guid projectId)
        {
            var member = await _context.ProjectMembers.FindAsync(userId, projectId);
            return member != null ? ProjectMemberConverter.ConvertFromDbModel(member) : null;
        }


        public async Task<List<ProjectMember>> GetRangeByProjectIdAsync(Guid projectId)
        {
            return await _context.ProjectMembers.Where(u => u.ProjectId == projectId)
            .Select(u => ProjectMemberConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }


        public async Task<List<ProjectMember>> GetRangeByUserIdAsync(Guid userId)
        {
            return await _context.ProjectMembers.Where(u => u.UserId == userId)
            .Select(u => ProjectMemberConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }

        public async Task RemoveAsync(Guid userId, Guid projectId)
        {
            var member = await _context.ProjectMembers.FindAsync(userId, projectId);
            if (member != null)
            {
                _context.ProjectMembers.Remove(member);
                await _context.SaveChangesAsync();
            }
        }


        public async Task RemoveRangeByProjectIdAsync(Guid projectId)
        {
            var members = await _context.ProjectMembers.Where(u => u.ProjectId == projectId).ToListAsync();
            _context.ProjectMembers.RemoveRange(members);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(ProjectMember member)
        {
            var memberDb = await _context.ProjectMembers.FindAsync(member.UserId, member.ProjectId);
            if (memberDb != null)
            {
                memberDb.Status = member.Status;
                await _context.SaveChangesAsync();
            }
        }
    }
}

