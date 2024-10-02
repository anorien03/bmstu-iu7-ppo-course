using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceAcc.ViewModels
{
	public class ProjectViewModel
	{
        [Required(ErrorMessage = "Please enter name of project")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Length must be from 3 to 50 characters")]
        public required string Name { get; set; }
    }
}

