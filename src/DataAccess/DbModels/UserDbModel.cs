using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    public class UserDbModel
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("login")]
        public string Login { get; set; }

        [Column("password")]
        public string Password { get; private set; }

        [Column("level")]
        public UserLevel Level { get; set; }

        IList<Project>? projects { get; set; }

        public UserDbModel(int id, string login, string password, UserLevel level)
        {
            Id = id;
            Login = login;
            Password = password;
            Level = level;
        }
    }
}

