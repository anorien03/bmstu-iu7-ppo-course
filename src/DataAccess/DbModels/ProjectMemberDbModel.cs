using System;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("project_members")]
    public class ProjectMemberDbModel
    {
        [BsonId]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public MemberStatus Status { get; set; }


        public ProjectMemberDbModel(Guid userId, Guid projectId, MemberStatus status)
        {
            UserId = userId;
            ProjectId = projectId;
            Status = status;
        }
    }
}

