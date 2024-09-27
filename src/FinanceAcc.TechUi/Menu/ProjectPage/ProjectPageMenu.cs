using System;
using FinanceAcc.TechUi.Members;
using FinanceAcc.TechUi.Menu;
using FinanceAcc.TechUi.Menu.ProjectList;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.Models;

namespace FinanceAcc.TechUi.Menu.ProjectPage
{
	public class ProjectPageMenu: BaseMenu
	{
        ServiceProviderExtension _serviceProviderExtension;
        private readonly User _user;
        private readonly ProjectDetailed _project;
        private Dictionary<Guid, User> _members = new Dictionary<Guid, User>();
        private Dictionary<Guid, Category> _categories = new Dictionary<Guid, Category>();
        private List<Record> _records = new List<Record>();

        public ProjectPageMenu(ServiceProviderExtension serviceProviderExtension, User user, ProjectDetailed project)
        {
            _serviceProviderExtension = serviceProviderExtension;
            _user = user;
            _project = project;

        }

        protected override Dictionary<int, MenuItem> Menu => new Dictionary<int, MenuItem> {
            { 1, new MenuItem("Add record") },
            { 2, new MenuItem("Filter records by category") },
            { 3, new MenuItem("Change list of members") },
            { 4, new MenuItem("Delete project") },
            { 5, new MenuItem("Exit") } };


        public async Task Run()
        {
            var option = new KeyValuePair<int, MenuItem>( 0, new MenuItem("") );

            do
            {
                Console.Clear();
                try
                {
                    _categories = (await _serviceProviderExtension.GetCategoryService().GetCategoriesByProjectIdAsync(_project.Id))
                        .ToDictionary(c => c.Id, c => c);
                    _members = (await _serviceProviderExtension.GetProjectService().GetUsersByProjectIdAsync(_project.Id))
                        .ToDictionary(c => c.Id, c => c);
                    _records = await _serviceProviderExtension.GetRecordService().GetRecordsAsync(_project.Id, null);

                    Console.WriteLine("\n Records:");
                    _records.ForEach(r =>
                        Console.WriteLine($"User: {(_members.ContainsKey(r.UserId) ? _members[r.UserId].Login : "removed")}, Category: {_categories[r.CategoryId].Name}, Sum: {r.Sum}, Date: {r.Date}"));

                }
                catch (ProjectNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (CategoryNotFoundException e)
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

                option = ReadOption();
                await NextState(option);
            }
            while (option.Key != 5);
        }




        protected async override Task NextState(KeyValuePair<int, MenuItem> option)
        {
            switch (option.Key)
            {
                case 1:
                    await new AddRecordMenu(_serviceProviderExtension, _user, _project, _categories).Run();
                    break;

                case 2:
                    await new FilterRecordsMenu(_serviceProviderExtension, _project, _categories).Run();
                    break;

                case 3:
                    await new MembersMenu(_serviceProviderExtension, _project, _members, _user).Run();
                    break;

                case 4:
                    await new DeleteProjectMenu(_serviceProviderExtension, _user, _project).Run();
                    break;

                case 5:
                    break;
            }
        }
    }
}

