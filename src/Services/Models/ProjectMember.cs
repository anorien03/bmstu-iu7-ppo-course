using System;
using Services.Models.Enums;

namespace Services.Models
{
	public class ProjectMember
	{
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public MemberStatus Status{ get; set; }


		public ProjectMember(Guid userId, Guid projectId, MemberStatus status)
		{
			UserId = userId;
			ProjectId = projectId;
			Status = status;
		}
	}
}

