using System;
using Services.Models;

namespace DataAccess.DbModels.DbModelConverters
{
    public static class ProjectMemberConverter
    {
        public static ProjectMemberDbModel ConvertToDbModel(ProjectMember projectMember)
        {
            return new ProjectMemberDbModel(
                userId: projectMember.UserId,
                projectId: projectMember.ProjectId,
                status: projectMember.Status);
        }


        public static ProjectMember ConvertFromDbModel(ProjectMemberDbModel projectMember)
        {
            return new ProjectMember(
                userId: projectMember.UserId,
                projectId: projectMember.ProjectId,
                status: projectMember.Status);
        }
    }
}

