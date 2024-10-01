using System;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class ProjectPageViewModel
	{
        public ProjectDetailed project { get; set; }

        public List<Category> categories { get; set; }

        public List<Record> records { get; set; }

        public List<User> members { get; set; }
    }
}

