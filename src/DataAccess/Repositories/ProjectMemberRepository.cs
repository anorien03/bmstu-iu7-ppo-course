using System;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.MongoDB.DatabaseContext;
using MongoDB.Driver;
using Services.IRepository;
using Services.Models;
using Services.Models.Enums;
using SharpCompress.Common;

namespace DataAccess.MongoDB.Repositories
{
	public class ProjectMemberRepository: IProjectMemberRepository
    {
        private readonly MongoContext _context;
        private readonly IMongoCollection<ProjectMemberDbModel> _projectMembersCollection;

        public ProjectMemberRepository(MongoContext context)
        {
            _context = context;
            _projectMembersCollection = _context.GetProjectMembersCollection();
        }


        public async Task AddAsync(ProjectMember member)
        {

            var memberDb = ProjectMemberConverter.ConvertToDbModel(member);
            if ((await _projectMembersCollection.FindAsync(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId)).FirstOrDefault() == null)
                await _projectMembersCollection.InsertOneAsync(memberDb);
        }


        public async Task<int> CountProjectsAsync(Guid userId, MemberStatus status)
        {
            return (await _projectMembersCollection.FindAsync(u => u.UserId == userId && u.Status == status)).ToList().Count;
        }


        public async Task<ProjectMember?> GetByIdAsync(Guid userId, Guid projectId)
        {
            var member = (await _projectMembersCollection.FindAsync(m => m.UserId == userId && m.ProjectId == projectId)).FirstOrDefault();
            return member != null ? ProjectMemberConverter.ConvertFromDbModel(member) : null;
        }


        public async Task<List<ProjectMember>> GetRangeByProjectIdAsync(Guid projectId)
        {
            return (await _projectMembersCollection.FindAsync(u => u.ProjectId == projectId)).ToList()
            .Select(ProjectMemberConverter.ConvertFromDbModel).ToList();
        }


        public async Task<List<ProjectMember>> GetRangeByUserIdAsync(Guid userId)
        {
            return (await _projectMembersCollection.FindAsync(u => u.UserId == userId)).ToList()
            .Select(ProjectMemberConverter.ConvertFromDbModel)
            .ToList();
        }

        public async Task RemoveAsync(Guid userId, Guid projectId)
        {
           await _projectMembersCollection.DeleteOneAsync(m => m.UserId == userId && m.ProjectId == projectId);
        }


        public async Task RemoveRangeByProjectIdAsync(Guid projectId)
        {
            await _projectMembersCollection.DeleteManyAsync(u => u.ProjectId == projectId);
        }


        public async Task UpdateAsync(ProjectMember member)
        {
            var filterBuilder = Builders<ProjectMemberDbModel>.Filter;
            var filter = filterBuilder.Eq(m => m.UserId, member.UserId) & filterBuilder.Eq(m => m.ProjectId, member.ProjectId);
            var update = Builders<ProjectMemberDbModel>.Update
                .Set(u => u.Status, member.Status);

            await _projectMembersCollection.UpdateOneAsync(filter, update);
        }
    }
}

