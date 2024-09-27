using System;


namespace Services.Models
{
	public class Record
	{
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid CategoryId { get; set; }

        public int Sum { get; set; }

        public string? Note { get; set; }

        public DateOnly Date { get; set; }


        public Record(Guid id, Guid userId, Guid projectId, Guid categoryId, int sum, string? note, DateOnly date)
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
