using System;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.TechUi.Menu.ProjectPage
{
    public class AddRecordMenu
    {
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly ProjectDetailed _project;
        private readonly Dictionary<Guid, Category> _categories;

        public AddRecordMenu(ServiceProviderExtension serviceProviderExtension, User user, ProjectDetailed project, Dictionary<Guid, Category> categories)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _project = project;
            _categories = categories;
        }


        public async Task Run()
        {
            Console.Clear();
            Console.WriteLine("\nCreating record form\n");

            Console.WriteLine("Categories: \n");
            foreach (KeyValuePair<Guid, Category> category in _categories)
            {
                Console.WriteLine($"Category: {category.Value.Id} - {category.Value.Name}");
            }

            Console.Write("\nCategory id:   ");
            var categoryIdInput = Console.ReadLine() ?? "";
            Guid categoryId;

            Console.Write("Sum:   ");
            var sumInput = Console.ReadLine() ?? "";
            int sum = 0;

            Console.Write("Date:   ");
            var dateInput = Console.ReadLine() ?? "";
            DateOnly date;

            Console.Write("Note:   ");
            var noteInput = Console.ReadLine() ?? "";

            if (categoryIdInput == "" && sumInput == "" && dateInput == "")
                return;


            if (!Guid.TryParse(categoryIdInput, out categoryId))
            {
                Console.WriteLine("Incorrect category");
                Console.ReadLine();
                return;

            }

            if (!Int32.TryParse(sumInput, out sum))
            {
                Console.WriteLine("Incorrect sum");
                Console.ReadLine();
                return;

            }

            if (!DateOnly.TryParse(dateInput, out date))
            {
                Console.WriteLine("Incorrect date");
                Console.ReadLine();
                return;

            }

            try
            {
                var record = new Record(Guid.NewGuid(), _user.Id, _project.Id, categoryId, sum, noteInput, date);
                await _serviceProviderExtension.GetRecordService().AddRecordAsync(record);
                Console.WriteLine("Record has been added");
                Console.ReadLine();
            }
            catch (UserNotInvitedToProjectException e)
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
            catch (InvalidDateException e)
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

