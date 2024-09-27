using System;
using System.Reflection.Emit;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.TechUi.Menu.ProjectList
{
	public class EnterProjectMenu
	{
		ServiceProviderExtension _serviceProviderExtension;
		private readonly User _user;
		private readonly List<ProjectDetailed> _projects;

		public EnterProjectMenu(ServiceProviderExtension serviceProviderExtension, User user, List<ProjectDetailed> projects)
		{
			_serviceProviderExtension = serviceProviderExtension;
			_user = user;
			_projects = projects;
		}


		public ProjectDetailed? Run()
		{
			if (_projects.Count == 0)
			{
                Console.WriteLine("\nYou must create any project at first.   ");
                Console.ReadLine();
                return null;
            }

            Console.Write("\nPlease, enter project's id from the list   ");
            var input = Console.ReadLine() ?? "";
            Guid id;

            if (Guid.TryParse(input, out id))
            {
                var project = _projects.Find(p => p.Id == id);
                if (project == null)
                {
                    Console.WriteLine("Incorrect id. Please, try again");
                    Console.ReadLine();
                    return null;
                }

                if (project.UserStatus == MemberStatus.Invited)
                {
                    Console.WriteLine("You must accept invitation to the project at first.   ");
                    Console.ReadLine();
                    return null;
                }

                return project;

            }
            else if (input == "")
            {
                return null;
            }
            else
            {
                Console.WriteLine("Incorrect id.");
                Console.ReadLine();
                return null;
            }
        }
	}
}


