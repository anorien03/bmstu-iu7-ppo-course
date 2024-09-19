using System;
using Microsoft.Extensions.Logging;
using Services.Exceptions.AuthServiceExeptions;
using Services.IRepository;
using Services.IService;
using Services.Models;

namespace Services.Services
{
	public class AuthService: IAuthService
	{
        private readonly IUserRepository _userRepository;
        private readonly ILogger<AuthService> _logger;

		public AuthService(IUserRepository userRepository, ILogger<AuthService> logger)
		{
            _userRepository = userRepository ?? throw new ArgumentNullException();
            _logger = logger;
		}


        public async Task<User> Login(string login, string password)
        {
            var user = await _userRepository.GetByLoginAsync(login);

            if (user == null)
            {
                _logger.LogInformation($"User with login {login} not found");
                throw new UserLoginNotFoundException($"User with login {login} not found");
                
            }

            if (!user.VerifyPassword(password))
            {
                _logger.LogInformation($"Password is incorrect for user with id {user.Id}");
                throw new IncorrectPasswordException("Incorrect password");
            }

            _logger.LogInformation($"User with id {user.Id} has logged in");
            return user;
        }


        public async Task Register(User user, string password)
        {
            if (await _userRepository.GetByLoginAsync(user.Login) != null)
            {
                _logger.LogInformation($"User with login {user.Login} already exists");
                throw new UserLoginAlreadyExistsException($"User with login {user.Login} already exists");
            }

            user.SetPassword(password);
            var newUserId = await _userRepository.AddAsync(user);
            _logger.LogInformation($"User with id {newUserId} has registered");

        }
    }
}

