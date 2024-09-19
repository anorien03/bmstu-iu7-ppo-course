// See https://aka.ms/new-console-template for more information
using FinanceAcc.TechUi;
using FinanceAcc.TechUi.Menu.AuthMenu;
using Serilog;

try
{
    var _serviceProviderExtension = new ServiceProviderExtension();
    await new AuthMenu(_serviceProviderExtension).Run();
}
catch(Exception e)
{
    Log.Error(e, "Something went wrong!");
}
finally
{
    Log.CloseAndFlush();
}






