using System;
using Services.Models;

namespace FinanceAcc.TechUi.Menu.Members
{
	public class RemoveMemberMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly ProjectDetailed _project;

        public RemoveMemberMenu(ServiceProviderExtension serviceProviderExtension, User user, ProjectDetailed project)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _project = project;
        }


        public async Task Run()
        {
            Console.WriteLine("\nRemoving user form\n");

            Console.Write("Login:   ");
            var login = Console.ReadLine() ?? "";

            if (login != "")
            {
                try
                {
                    var user = await _serviceProviderExtension.GetUserService().GetUserByLoginAsync(login);
                    await _serviceProviderExtension.GetProjectService().RemoveUserFromProjectAsync(user.Id, _project.Id);

                    Console.WriteLine($"User {user.Login} has been removed");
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

