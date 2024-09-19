using System;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinanceAcc.TechUi.Menu.ProjectPage
{
	public class FilterRecordsMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly ProjectDetailed _project;
        private readonly Dictionary<int, Category> _categories;

        public FilterRecordsMenu(ServiceProviderExtension serviceProviderExtension, ProjectDetailed project, Dictionary<int, Category> categories)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _project = project;
            _categories = categories;
        }


        public async Task Run()
        {
            Console.Clear();
            if (_categories.Count == 0)
            {
                Console.Write("\nProject doesn't contain any categories   ");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("\nCategories: \n");
            foreach (KeyValuePair<int, Category> category in _categories)
            {
                Console.WriteLine($"Category: {category.Value.Id} - {category.Value.Name}");
            }

            Console.Write("\nEnter category id from the list:   ");
            var categoryIdInput = Console.ReadLine();
            int categoryId = 0;

            if (Int32.TryParse(categoryIdInput, out categoryId))
            {
                try
                {
                    var records = await _serviceProviderExtension.GetRecordService().GetRecordsAsync(_project.Id, categoryId);
                    var category = _categories[categoryId];

                    Console.WriteLine($"Category: {category.Name}\n");

                    Console.WriteLine("\n Records:\n");
                    records.ForEach(r =>
                        Console.WriteLine($" Category: {_categories[r.CategoryId].Name}, Sum: {r.Sum}, Date: {r.Date}"));

                    Console.ReadLine();
                }
                catch (ProjectNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (CategoryNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (Exception e)
                {
                    Log.Logger.Warning(e, "Data access layer error");
                    Console.WriteLine("Data access layer error");
                    Console.ReadLine();
                }

            }

        }

    }
}

