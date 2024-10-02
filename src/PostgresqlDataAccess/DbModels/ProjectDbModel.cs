using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PostgresqlDataAccess.DbModels;
using Services.Models;

namespace DataAccess.DbModels
{
    [Table("projects")]
    public class ProjectDbModel
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("name", TypeName = "varchar(64)")]
        public string Name { get; set; }


        public List<UserDbModel>? Users { get; set; }
        public List<ProjectMemberDbModel>? ProjectMembers { get; set; }
        public List<CategoryDbModel>? Categories { get; set; }
        public List<RecordDbModel>? Records { get; set; }
        public List<AimDbModel>? Aims { get; set; }


        public ProjectDbModel(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

