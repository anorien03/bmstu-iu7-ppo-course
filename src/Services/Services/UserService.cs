using System;
using Microsoft.Extensions.Logging;
using Services.Exceptions.AuthServiceExeptions;
using Services.IRepository;
using Services.IService;
using Services.Models;

namespace Services.Services
{
	public class UserService: IUserService
	{
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository  = userRepository ?? throw new ArgumentNullException();
            _logger = logger;
        }


        public async Task<User> GetUserByLoginAsync(string login)
        {
            
            var user = await _userRepository.GetByLoginAsync(login);
            
            if (user == null)
            {
                _logger.LogInformation($"User with login {login} not found");
                throw new UserLoginNotFoundException($"User with login {login} not found");
            }
            return user;
        }


        public async Task<User> GetUserByIdAsync(Guid id)
        {

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                _logger.LogInformation($"User with id {id} not found");
                throw new UserNotFoundException($"User with login {id} not found");
            }
            return user;
        }

    }
}

