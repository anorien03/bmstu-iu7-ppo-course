using System;
using System.ComponentModel.DataAnnotations;

namespace Services.Models
{
	public class Category
	{
		public Guid Id { get; set; }

		public Guid ProjectId { get; set; }

        public string Name { get; set; }


        public Category(Guid id, Guid projectId, string name)
		{
			Id = id;
            ProjectId = projectId;
			Name = name;
		}
    }
}

