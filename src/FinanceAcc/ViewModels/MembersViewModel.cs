using System;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class MembersViewModel
	{
        public List<UserDetailed> Members { get; set; } = new List<UserDetailed>();

        public Guid ProjectId { get; set; }
    }
}

