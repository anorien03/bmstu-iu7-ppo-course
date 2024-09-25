using System;
using Services.Exceptions.AuthServiceExeptions;
using Services.IRepository;
using Services.IService;
using Services.Models;
using Services.Services;
using Moq;
using Xunit;
using Services.Models.Enums;
using Microsoft.Extensions.Logging;

namespace FinanceAcc.Tests.UnitTests.Services
{
	public class UserServiceUnitTests
	{
        private readonly IUserService _userService;
        private readonly Mock<IUserRepository> _mockUserRepository = new();
        private readonly Mock<ILogger<UserService>> _mockLogger = new();

        public UserServiceUnitTests()
		{
			_userService = new UserService(_mockUserRepository.Object, _mockLogger.Object);
		}


		[Fact]
		public async void GetUserByLoginNotFoundTest()
		{
            var users = CreateListOfUsers();
            var login = "blueberry";

            _mockUserRepository.Setup(repo => repo.GetByLoginAsync(login)).ReturnsAsync(users.Find(u => u.Login == login)!);

            async Task<User> Result() => await _userService.GetUserByLoginAsync(login);

            await Assert.ThrowsAsync<UserLoginNotFoundException>(Result);
		}


        [Fact]
        public async void GetUserByLoginOkTest()
        {
            var users = CreateListOfUsers();
            var login = "cherry";
            var expectedUser = users[1];

            _mockUserRepository.Setup(repo => repo.GetByLoginAsync(login)).ReturnsAsync(users.Find(u => u.Login == login)!);

            var returnedUser = await _userService.GetUserByLoginAsync(login);

            Assert.Equal(expectedUser, returnedUser);
        }


        public List<User> CreateListOfUsers()
        {
            var users = new List<User>()
            {
                new User(Guid.NewGuid(), "ladybird", "redautumn", UserLevel.Free),
                new User(Guid.NewGuid(), "cherry", "blood", UserLevel.Gold),
                new User(Guid.NewGuid(), "nastyrat", "gypsy", UserLevel.Silver),
                new User(Guid.NewGuid(), "anorien", "12345", UserLevel.Gold)
            };

            foreach (var user in users)
            {
                user.SetPassword(user.PasswordHash != null ? user.PasswordHash : "aaaaaaaaa");
                Console.Write(user.PasswordHash);
            }

            return users;
        }
    }
}

