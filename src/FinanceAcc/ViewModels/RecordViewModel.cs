using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Services.Models;

namespace FinanceAcc.ViewModels
{
	public class RecordViewModel
	{
        [Range(1, 10000000, ErrorMessage = "Sum must be positive")]
        public required int Sum { get; set; }

        public required DateOnly Date { get; set; }

        public required Guid CategoryId { get; set; }

        public required Guid ProjectId { get; set; }

        public List<Category> Categories { get; set; } = new List<Category>();

        public string? Note { get; set; }
    }
}

