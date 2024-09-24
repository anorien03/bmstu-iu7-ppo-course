using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;

namespace DataAccess.DbModels
{
    [Table("categories")]
    public class CategoryDbModel
    {
        [Key]
        [Column("id")]
        [BsonId]
        public int Id { get; set; }

        [ForeignKey("Project")]
        [Column("project_id")]
        public int ProjectId { get; set; }

        [Column("name", TypeName = "varchar(64)")]
        public string Name { get; set; }


        public ProjectDbModel? Project { get; set; }
        public List<RecordDbModel>? Records { get; set; }


        public CategoryDbModel(int id, int projectId, string name)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
        }
    }
}

