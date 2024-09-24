using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;

namespace DataAccess.DbModels
{
    [Table("records")]
    public class RecordDbModel
    {
        [Key]
        [Column("id")]
        [BsonId]
        public int Id { get; set; }

        [ForeignKey("User")]
        [Column("user_id")]
        public int UserId { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public int ProjectId { get; set; }

        [ForeignKey("Category")]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("sum")]
        public int Sum { get; set; }

        [Column("note", TypeName = "varchar(128)")]
        public string? Note { get; set; }

        [Column("date")]
        public DateOnly Date { get; set; }


        public UserDbModel? User { get; set; }
        public ProjectDbModel? Project { get; set; }
        public CategoryDbModel? Category { get; set; }


        public RecordDbModel(int id, int userId, int projectId, int categoryId, int sum, string? note, DateOnly date)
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

