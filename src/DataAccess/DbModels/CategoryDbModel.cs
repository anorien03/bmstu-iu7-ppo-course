using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.DbModels
{
    [Table("categories")]
    public class CategoryDbModel
    {
<<<<<<< HEAD
        [Key]
        [Column("id")]
        public int Id { get; set; }
=======
        [BsonId]
        public Guid Id { get; set; }
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

        public Guid ProjectId { get; set; }

        public string Name { get; set; }


        public CategoryDbModel(Guid id, Guid projectId, string name)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
        }
    }
}

