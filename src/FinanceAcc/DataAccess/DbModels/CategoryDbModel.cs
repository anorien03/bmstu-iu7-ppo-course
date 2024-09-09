using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceAcc.DataAccess.DbModels
{
	public class CategoryDbModel
	{
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public int ProjectId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        public ProjectDbModel? Project { get; set; }


        public CategoryDbModel(int id, int projectId, string name)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
        }
    }
}

