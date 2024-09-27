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
<<<<<<< HEAD
        [Key]
        [Column("id")]
        public int Id { get; set; }
=======
        [BsonId]
        public Guid Id { get; set; }
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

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

