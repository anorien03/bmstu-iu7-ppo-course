using System;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class AimsViewModel
	{
        public List<Aim> Aims { get; set; } = new List<Aim>();

        public Guid ProjectId { get; set; }
    }
}

