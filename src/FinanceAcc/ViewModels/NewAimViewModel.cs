using System;
using Services.Models;
using System.ComponentModel.DataAnnotations;

namespace FinanceAcc.ViewModels
{
	public class NewAimViewModel
	{
        public required Guid ProjectId { get; set; }

        public required DateOnly Start { get; set; }

        public required DateOnly End { get; set; }

        [Range(1, 100000000, ErrorMessage = "Limit must be positive")]
        public required int Limit { get; set; }

        public required bool IsRequired { get; set; }

    }
}

