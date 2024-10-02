using System;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class ProjectsListViewModel
	{
		public List<ProjectDetailed> projects { get; set; }

		public KeyValuePair<Guid, string>? message { get; set; }
	}
}
