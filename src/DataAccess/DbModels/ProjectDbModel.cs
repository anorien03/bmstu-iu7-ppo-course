using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;
using Services.Models;

namespace DataAccess.DbModels
{
    [Table("projects")]
    public class ProjectDbModel
    {
        [BsonId]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public ProjectDbModel(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

