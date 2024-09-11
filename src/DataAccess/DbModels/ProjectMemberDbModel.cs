using System;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("project_members")]
    public class ProjectMemberDbModel
    {
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("project_id")]
        public int ProjectId { get; set; }

        [Column("status", TypeName = "varchar(64)")]
        public MemberStatus Status { get; set; }


        public UserDbModel? User { get; set; }
        public ProjectDbModel? Project { get; set; }


        public ProjectMemberDbModel(int userId, int projectId, MemberStatus status)
        {
            UserId = userId;
            ProjectId = projectId;
            Status = status;
        }
    }
}

