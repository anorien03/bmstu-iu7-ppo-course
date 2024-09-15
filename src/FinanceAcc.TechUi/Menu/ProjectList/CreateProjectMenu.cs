using System;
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
                    var project = new Project(name);
                    var projectId = await _serviceProviderExtension.GetProjectService().CreateProjectAsync(_user, project);
                    await _serviceProviderExtension.GetCategoryService().AddCategoriesToProjectAsync(projectId);
                    return;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
            }
        }
    }
}

