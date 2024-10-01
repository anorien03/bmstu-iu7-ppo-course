using System;
using Services.Models;

namespace Services.IService
{
	public interface IUserService
	{
		Task<User> GetUserByLoginAsync(string login);

        Task<User> GetUserByIdAsync(Guid id);
    }
}

