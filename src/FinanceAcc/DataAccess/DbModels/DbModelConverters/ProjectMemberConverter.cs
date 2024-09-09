using System;
using FinanceAcc.Models;

namespace FinanceAcc.DataAccess.DbModels.DbModelConverters
{
	public class ProjectMemberConverter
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

