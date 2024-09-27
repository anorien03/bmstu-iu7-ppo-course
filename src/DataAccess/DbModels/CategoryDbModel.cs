using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;

namespace DataAccess.DbModels
{
    [Table("categories")]
    public class CategoryDbModel
    {
        [BsonId]
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string Name { get; set; }


        public CategoryDbModel(Guid id, Guid projectId, string name)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
        }
    }
}

