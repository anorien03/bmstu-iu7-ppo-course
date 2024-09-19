using System;
using Services.IService;
using Services.Models;
using Microsoft.Extensions.DependencyInjection;
using Services.Services;
using Services.Models.Enums;
using FinanceAcc.TechUi.Menu.ProjectList;

namespace FinanceAcc.TechUi.Menu.AuthMenu
{
    public class AuthMenu : BaseMenu
	{
        private readonly ServiceProviderExtension _serviceProviderExtension;

        private User? _user = null;
        protected override Dictionary<int, MenuItem> Menu => new Dictionary<int, MenuItem>
		{
			{1, new MenuItem("Sign Up") },
			{2, new MenuItem("Log In") },
			{3, new MenuItem("Exit") } 
		};


        public AuthMenu(ServiceProviderExtension serviceProviderExtension)
		{
            _serviceProviderExtension = serviceProviderExtension;
        }


        public async Task Run()
		{
            var option = new KeyValuePair<int, MenuItem>(0, new MenuItem(""));
            do
            {
                Console.Clear();
                option = ReadOption();
                if (option.Key != 3)
                {
                    await NextState(option);
                }
                

            } while (option.Key != 3);
            Console.WriteLine($"Bye, {(_user != null ? _user.Login : "Anonim")}");
            Console.ReadLine();
        }

        protected override async Task NextState(KeyValuePair<int, MenuItem> option)
        {
            if (option.Key == 1)
			{
				_user = await new RegistrationMenu(_serviceProviderExtension).Run();
            }

			if (option.Key == 2)
			{
               _user = await new LoginMenu(_serviceProviderExtension).Run();
            }


			if (_user != null)
            {
                await new ProjectListMenu(_serviceProviderExtension, _user).Run();
            }
            
        }
    }
}

