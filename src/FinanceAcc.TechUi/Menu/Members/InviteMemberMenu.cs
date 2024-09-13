using System;
using Services.Models;

namespace FinanceAcc.TechUi.Menu.Members
{
	public class InviteMemberMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly ProjectDetailed _project;

        public InviteMemberMenu(ServiceProviderExtension serviceProviderExtension, User user, ProjectDetailed project)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _project = project;
        }


        public async Task Run()
        {
            Console.WriteLine("\nInviting user form\n");

            Console.Write("Login:   ");
            var login = Console.ReadLine() ?? "";

            if (login != "")
            {
                try
                {
                    var user =  await _serviceProviderExtension.GetUserService().GetUserByLoginAsync(login);
                    await _serviceProviderExtension.GetProjectService().InviteUserAsync(user.Id, _project.Id);

                    Console.WriteLine($"User {user.Login} has been invited");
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

