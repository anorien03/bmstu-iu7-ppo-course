using System;
using Services.Models;

namespace FinanceAcc.TechUi.Menu.ProjectPage
{
	public class DeleteProjectMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly ProjectDetailed _project;

        public DeleteProjectMenu(ServiceProviderExtension serviceProviderExtension, User user, ProjectDetailed project)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _project = project;
        }


        public async Task Run()
        {
            Console.Clear();
            Console.WriteLine("\nDeleting project form\n");

            Console.Write("Enter 1 if you want to delete the project");
            var input = Console.ReadLine() ?? "";
            int isDeleted = 0;

            if (Int32.TryParse(input, out isDeleted) && isDeleted == 1)
            {
                try
                {
                    if (_project.UserStatus == Services.Models.Enums.MemberStatus.Admin)
                        await _serviceProviderExtension.GetProjectService().DeleteProjectAsync(_user.Id, _project.Id);
                    else
                        await _serviceProviderExtension.GetProjectService().RemoveUserFromProjectAsync(_user.Id, _project.Id);

                    Console.WriteLine("Project has been deleted");
                    Console.ReadLine();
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

