using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceAcc.DataAccess.DbModels
{
	public class RecordDbModel
	{
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("project_id")]
        public int ProjectId { get; set; }

        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("sum")]
        public int Sum { get; set; }

        [Column("note")]
        public string? Note { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }


        public RecordDbModel(int id, int userId, int projectId, int categoryId, int sum, string? note, DateTime date)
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

