using System;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("project_members")]
    public class ProjectMemberDbModel
    {
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("project_id")]
        public Guid ProjectId { get; set; }

        [Column("status")]
        public MemberStatus Status { get; set; }


        public UserDbModel? User { get; set; }
        public ProjectDbModel? Project { get; set; }


        public ProjectMemberDbModel(Guid userId, Guid projectId, MemberStatus status)
        {
            UserId = userId;
            ProjectId = projectId;
            Status = status;
        }
    }
}

