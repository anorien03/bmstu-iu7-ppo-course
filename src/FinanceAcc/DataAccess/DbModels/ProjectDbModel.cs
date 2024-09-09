using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinanceAcc.Models;

namespace FinanceAcc.DataAccess.DbModels
{
	public class ProjectDbModel
	{
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        IList<User>? users { get; set; }

        public ProjectDbModel(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

