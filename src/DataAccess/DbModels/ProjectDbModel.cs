using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Services.Models;

namespace DataAccess.DbModels
{
    [Table("projects")]
    public class ProjectDbModel
    {
<<<<<<< HEAD
        [Key]
        [Column("id")]
        public int Id { get; set; }
=======
        [BsonId]
        public Guid Id { get; set; }
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

        public string Name { get; set; }

        public ProjectDbModel(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

