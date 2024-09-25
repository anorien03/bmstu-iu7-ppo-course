using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;
using Services.Models;
using Services.Models.Enums;

namespace DataAccess.DbModels
{
    [Table("users")]
    public class UserDbModel
    {
        [BsonId]
        public Guid Id { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public UserLevel Level { get; set; }


        public UserDbModel(Guid id, string login, string password, UserLevel level)
        {
            Id = id;
            Login = login;
            Password = password;
            Level = level;
        }
    }
}

