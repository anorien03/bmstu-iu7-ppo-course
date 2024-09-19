using System;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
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
                catch (UserLoginNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (UnableRemoveAdminException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (UserNotInvitedToProjectException e)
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

