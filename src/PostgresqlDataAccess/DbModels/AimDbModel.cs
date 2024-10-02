using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccess.DbModels;

namespace PostgresqlDataAccess.DbModels
{
	public class AimDbModel
	{
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public Guid ProjectId { get; set; }

        [Column("start")]
        public DateOnly Start { get; set; }

        [Column("end")]
        public DateOnly End { get; set; }

        [Column("limit")]
        public int Limit { get; set; }

        [Column("is_required")]
        public bool IsRequired { get; set; }


        public ProjectDbModel? Project { get; set; }

        public AimDbModel(Guid id, Guid projectId, DateOnly start, DateOnly end, int limit, bool isRequired)
        {
            Id = id;
            ProjectId = projectId;
            Start = start;
            End = end;
            Limit = limit;
            IsRequired = isRequired;
        }
    }
}

