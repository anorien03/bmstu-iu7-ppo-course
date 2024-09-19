using System;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.TechUi.Menu.ProjectList
{
	public class AcceptOrRefuseInvitationMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly List<ProjectDetailed> _projects;
        private readonly bool _isAccepted;

        public AcceptOrRefuseInvitationMenu(ServiceProviderExtension serviceProviderExtension, User user, List<ProjectDetailed> projects, bool isAccepted)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _projects = projects;
            _isAccepted = isAccepted;
        }


        public async Task Run()
        {
            if (_projects.Count == 0 && _projects.FindAll(p => p.UserStatus == MemberStatus.Invited).Count == 0)
            {
                Console.WriteLine("\nYou don't have any invitations.   ");
                Console.ReadLine();
                return;
            }

            Console.Write("\nPlease, enter project's id from the list   ");
            var input = Console.ReadLine() ?? "";
            var id = 0;

            if (Int32.TryParse(input, out id))
            {
                try
                {
                    if (_isAccepted)
                        await _serviceProviderExtension.GetProjectService().AcceptInvitingAsync(_user, id);
                        
                    else
                        await _serviceProviderExtension.GetProjectService().RefuseInvitingAsync(_user.Id, id);
                }
                catch (UserNotInvitedToProjectException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (UserHasAlreadyJoinedException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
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
            else if (input == "")
            {
                return; 
            }
            else
            {
                Console.WriteLine("Incorrect id. Please, try again");
                Console.ReadLine();
            }
        }
    }
}

