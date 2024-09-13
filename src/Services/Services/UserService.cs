using System;
using Services.Exceptions.AuthServiceExeptions;
using Services.IRepository;
using Services.IService;
using Services.Models;

namespace Services.Services
{
	public class UserService: IUserService
	{
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository  = userRepository ?? throw new ArgumentNullException();
        }


        public async Task<User> GetUserByLoginAsync(string login)
        {
            
            var user = await _userRepository.GetByLoginAsync(login);

            return user ?? throw new UserLoginNotFoundException($"User with login {login} not found");
        }

    }
}

