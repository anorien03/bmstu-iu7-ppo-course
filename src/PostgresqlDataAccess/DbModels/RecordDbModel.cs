using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.DbModels
{
    [Table("records")]
    public class RecordDbModel
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [ForeignKey("User")]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public Guid ProjectId { get; set; }

        [ForeignKey("Category")]
        [Column("category_id")]
        public Guid CategoryId { get; set; }

        [Column("sum")]
        public int Sum { get; set; }

        [Column("note", TypeName = "varchar(128)")]
        public string? Note { get; set; }

        [Column("date")]
        public DateOnly Date { get; set; }


        public UserDbModel? User { get; set; }
        public ProjectDbModel? Project { get; set; }
        public CategoryDbModel? Category { get; set; }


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

