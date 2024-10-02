using System;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class ProjectPageViewModel
	{
        public ProjectDetailed Project { get; set; }

        public List<Category> Categories { get; set; }

        public List<Record> Records { get; set; }

        public List<User> Members { get; set; }
    }
}

