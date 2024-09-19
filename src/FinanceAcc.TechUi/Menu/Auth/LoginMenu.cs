using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.IService;
using Services.Models;
using Services.Services;

namespace FinanceAcc.TechUi.Menu.AuthMenu
{
	public class LoginMenu
	{
        ServiceProviderExtension _serviceProviderExtension;

        public LoginMenu(ServiceProviderExtension serviceProviderExtension)
        {
            _serviceProviderExtension = serviceProviderExtension;
        }


        public async Task<User?> Run()
        {
            Console.WriteLine("\nLog In form\n");

            Console.Write("Login:   ");
            var login = Console.ReadLine() ?? "";

            Console.Write("Password:   ");
            var password = Console.ReadLine() ?? "";

            if (login != "" && password != "")
            {
                try
                {
                    return await _serviceProviderExtension.GetAuthService().Login(login, password);
                }
                catch (UserLoginNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                    Console.WriteLine(e.Message);
                    Console.ReadLine();
                }
                catch (IncorrectPasswordException e)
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

