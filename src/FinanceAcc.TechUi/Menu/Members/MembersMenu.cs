using System;
using FinanceAcc.TechUi.Menu;
using FinanceAcc.TechUi.Menu.Members;
using FinanceAcc.TechUi.Menu.ProjectList;
using FinanceAcc.TechUi.Menu.ProjectPage;
using Services.Models;

namespace FinanceAcc.TechUi.Members
{
    public class MembersMenu : BaseMenu
    {
        ServiceProviderExtension _serviceProviderExtension;
        private readonly ProjectDetailed _project;
        private readonly Dictionary<Guid, User> _members;
        private readonly User _user;

        protected override Dictionary<int, MenuItem> Menu => new Dictionary<int, MenuItem> {
            { 1, new MenuItem("Invite member to project") },
            { 2, new MenuItem("Remove member from project") },
            { 3, new MenuItem("Exit") } };


        public MembersMenu(ServiceProviderExtension serviceProviderExtension, ProjectDetailed project, Dictionary<Guid, User> members, User user)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _project = project;
            _members = members;
            _user = user;
        }


        public async Task Run()
        {
            var option = new KeyValuePair<int, MenuItem>(0, new MenuItem(""));
            do
            {
                if (_project.UserStatus != Services.Models.Enums.MemberStatus.Admin)
                {
                    Console.WriteLine("You don't have access to this project");
                    Console.ReadLine();
                    return;
                }
                Console.Clear();
                Console.WriteLine("\nMembers: \n");
                foreach (KeyValuePair<Guid, User> member in _members)
                {
                    Console.WriteLine($"User: {member.Value.Id} - {member.Value.Login}");
                }

                option = ReadOption();
                await NextState(option);
            }
            while (option.Key != 3);
        }




        protected async override Task NextState(KeyValuePair<int, MenuItem> option)
        {
            switch (option.Key)
            {
                case 1:
                    await new InviteMemberMenu(_serviceProviderExtension, _user, _project).Run();
                    break;

                case 2:
                    await new RemoveMemberMenu(_serviceProviderExtension, _user, _project).Run();
                    break;

                case 3:
                    break;
            }
        }
    }

}