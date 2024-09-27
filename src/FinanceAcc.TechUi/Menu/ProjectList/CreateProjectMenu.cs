using System;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.TechUi.Menu.ProjectList
{
	public class CreateProjectMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;

        public CreateProjectMenu(ServiceProviderExtension serviceProviderExtension, User user)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
        }


        public async Task Run()
        {
            Console.Clear();
            Console.WriteLine("\nCreating project form\n");

            Console.Write("Name:   ");
            var name = Console.ReadLine() ?? "";

            if (name != "")
            {
                try
                {
                    var project = new Project(Guid.NewGuid(), name);
                    var projectId = await _serviceProviderExtension.GetProjectService().CreateProjectAsync(_user, project);
                    await _serviceProviderExtension.GetCategoryService().AddCategoriesToProjectAsync(projectId);
                    return;
                }
                catch (UserLevelLimitReachedException e)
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

