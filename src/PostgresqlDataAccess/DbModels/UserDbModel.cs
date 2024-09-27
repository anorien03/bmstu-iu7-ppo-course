using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("users")]
    public class UserDbModel
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("login", TypeName = "varchar(64)")]
        public string Login { get; set; }

        [Column("password", TypeName = "varchar(128)")]
        public string Password { get; set; }

        [Column("level")]
        public UserLevel Level { get; set; }


        public List<ProjectDbModel>? Projects { get; set; }
        public List<ProjectMemberDbModel>? ProjectMembers { get; set; }
        public List<RecordDbModel>? Records { get; set; }


        public UserDbModel(Guid id, string login, string password, UserLevel level)
        {
            Id = id;
            Login = login;
            Password = password;
            Level = level;
        }
    }
}

