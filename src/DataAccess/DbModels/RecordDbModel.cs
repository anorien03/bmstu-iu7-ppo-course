using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.DbModels
{
    [Table("records")]
    public class RecordDbModel
    {
<<<<<<< HEAD
        [Key]
        [Column("id")]
        public int Id { get; set; }
=======
        [BsonId]
        public Guid Id { get; set; }
>>>>>>> a4d509e (Изменение типа идентификаторов на Guid, перенос выбора бд в config.json)

        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }
        public Guid CategoryId { get; set; }

        public int Sum { get; set; }

        public string? Note { get; set; }

        public DateOnly Date { get; set; }


        public RecordDbModel(Guid id, Guid userId, Guid projectId, Guid categoryId, int sum, string? note, DateOnly date)
        {
            Id = id;
            UserId = userId;
            ProjectId = projectId;
            CategoryId = categoryId;
            Sum = sum;
            Note = note;
            Date = date;
        }
    }
}

