using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.DbModels
{
    [Table("categories")]
    public class CategoryDbModel
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public Guid ProjectId { get; set; }

        [Column("name", TypeName = "varchar(64)")]
        public string Name { get; set; }


        public ProjectDbModel? Project { get; set; }
        public List<RecordDbModel>? Records { get; set; }


        public CategoryDbModel(Guid id, Guid projectId, string name)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
        }
    }
}

