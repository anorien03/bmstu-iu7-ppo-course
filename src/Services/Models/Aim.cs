using System;
using Services.Models.Enums;

namespace Services.Models
{
	public class Aim
	{
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public DateOnly Start { get; set; }

        public DateOnly End { get; set; }

        public int Total { get; set; }

        public int Limit { get; set; }

        public bool IsRequired { get; set; }


        public Aim(Guid id, Guid projectId, DateOnly start, DateOnly end, int limit, bool isRequired)
		{
            Id = id;
            ProjectId = projectId;
            Start = start;
            End = end;
            Total = 0;
            Limit = limit;
            IsRequired = isRequired;
		}


        public Aim(Guid id, Guid projectId, DateOnly start, DateOnly end, int limit, int total, bool isRequired)
        {
            Id = id;
            ProjectId = projectId;
            Start = start;
            End = end;
            Total = total;
            Limit = limit;
            IsRequired = isRequired;
        }
    }
}

