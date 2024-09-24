using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;
using Services.Models;

namespace DataAccess.DbModels
{
    [Table("projects")]
    public class ProjectDbModel
    {
        [Key]
        [Column("id")]
        [BsonId]
        public int Id { get; set; }

        [Column("name", TypeName = "varchar(64)")]
        public string Name { get; set; }


        public List<UserDbModel>? Users { get; set; }
        public List<ProjectMemberDbModel>? ProjectMembers { get; set; }
        public List<CategoryDbModel>? Categories { get; set; }
        public List<RecordDbModel>? Records { get; set; }


        public ProjectDbModel(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

