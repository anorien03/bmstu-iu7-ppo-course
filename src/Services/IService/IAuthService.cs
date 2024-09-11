using System;
using Services.Models;

namespace Services.IService
{
	public interface IAuthService
	{
		Task<User> Login(string login, string password);

		Task Register(User user, string password);
	}
}

