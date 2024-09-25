using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.IService;
using Services.Models;
using Services.Models.Enums;
using Services.Services;
using static System.Net.Mime.MediaTypeNames;

namespace FinanceAcc.TechUi.Menu.AuthMenu
{
	public class RegistrationMenu
	{
        private readonly ServiceProviderExtension _serviceProviderExtension;

        public RegistrationMenu(ServiceProviderExtension serviceProviderExtension)
        {
            _serviceProviderExtension = serviceProviderExtension;
        }


        public async Task<User?> Run()
        {
            Console.WriteLine("\nRegistration form\n");

            Console.Write("Login:   ");
            string login = Console.ReadLine() ?? "";

            Console.Write("Password:   ");
            var password = Console.ReadLine() ?? "";

            UserLevel level = (UserLevel) new Random().Next(0, 3);

            if (login != "" && password != "")
            {
                try
                {
                    var user = new User(Guid.NewGuid(), login, null, level);
                    await _serviceProviderExtension.GetAuthService().Register(user, password);
                    return await _serviceProviderExtension.GetAuthService().Login(login, password);
                }
                catch (UserLoginAlreadyExistsException e)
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
            return null;
        }
    }
}

