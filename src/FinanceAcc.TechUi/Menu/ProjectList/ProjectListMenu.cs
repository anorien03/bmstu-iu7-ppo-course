using System;
using FinanceAcc.TechUi.Menu.ProjectPage;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Models;

namespace FinanceAcc.TechUi.Menu.ProjectList
{
	public class ProjectListMenu: BaseMenu
	{
        private readonly ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
		private List<ProjectDetailed> _projects = new List<ProjectDetailed>(); 

        public ProjectListMenu(ServiceProviderExtension serviceProviderExtension, User user)
		{
			_serviceProviderExtension = serviceProviderExtension;
			_user = user;
		}


        protected override Dictionary<int, MenuItem> Menu => new Dictionary<int, MenuItem>
        {
            {1, new MenuItem("Enter the project") },
            {2, new MenuItem("Create project") },
            {3, new MenuItem("Accept invitation to project") },
            {4, new MenuItem("Reject invitation to project") },
            {5, new MenuItem("Exit") }
        };


        public async Task Run()
		{
            var option = new KeyValuePair<int, MenuItem>(0, new MenuItem(""));
            do
            {
                Console.Clear();
                try
                {
                    _projects = await _serviceProviderExtension.GetProjectService().GetProjectsByUserIdAsync(_user.Id);
                    Console.WriteLine($"Hello, {_user.Login}. Your level is {_user.Level}");
                    Console.WriteLine($"Here are your projects:");
                    _projects.ForEach(p => Console.WriteLine($"{p.Id} - {p.Name}   {p.UserStatus}"));

                    option = ReadOption();
                    await NextState(option);
                }
                catch (UserNotFoundException e)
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
            while (option.Key != 5);

        }

        protected async override Task NextState(KeyValuePair<int, MenuItem> option)
        {
            switch(option.Key){
                case 1:
                    var project = new EnterProjectMenu(_serviceProviderExtension, _user, _projects).Run();
                    if (project != null)
                        await new ProjectPageMenu(_serviceProviderExtension, _user, project).Run();
                    break;

                case 2:
                    await new CreateProjectMenu(_serviceProviderExtension, _user).Run();
                    break;

                case 3:
                    await new AcceptOrRefuseInvitationMenu(_serviceProviderExtension, _user, _projects, true).Run();
                    break;

                case 4:
                    await new AcceptOrRefuseInvitationMenu(_serviceProviderExtension, _user, _projects, false).Run();
                    break;

                case 5:
                    break;
            }
        }
    }
}

