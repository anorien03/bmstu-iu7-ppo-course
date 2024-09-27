using System;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("project_members")]
    public class ProjectMemberDbModel
    {
<<<<<<< HEAD
        [Column("user_id")]
        public int UserId { get; set; }
=======
        [BsonId]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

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

