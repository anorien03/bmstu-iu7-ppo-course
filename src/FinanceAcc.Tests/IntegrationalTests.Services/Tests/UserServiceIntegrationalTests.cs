using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Services.Exceptions.AuthServiceExeptions;
using Services.Models;
using Services.Models.Enums;
using Services.Services;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{

	public class UserServiceIntegrationalTests
	{
        private readonly InMemoryDbContext _context;
        private readonly UserService _userService;
        private readonly Mock<ILogger<UserService>> _mockLogger = new();

        public UserServiceIntegrationalTests()
		{
			_context = new InMemoryDbContext("UserService");
			_userService = new UserService(_context._userRepository, _mockLogger.Object);
        }


        [Fact]
        public async void GetUserByLoginOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var login = "cherry";
            var expectedUser = new User(users[1].Id, "cherry", "blood", UserLevel.Gold);

            var returnedUser = await _userService.GetUserByLoginAsync(login);

            Assert.Equal(expectedUser.Id, returnedUser.Id);
            Assert.True(returnedUser.VerifyPassword(expectedUser.PasswordHash ?? ""));
            Assert.Equal(expectedUser.Login, returnedUser.Login);
            Assert.Equal(expectedUser.Level, returnedUser.Level);
        }


        [Fact]
        public async  void GetUserByLoginNotFoundTest()
        {
            await _context.InsertMoqUsers();
            var login = "Peter";

            async Task<User> Result() => await _userService.GetUserByLoginAsync(login);

            await Assert.ThrowsAsync<UserLoginNotFoundException>(Result);
        }

    }
}

