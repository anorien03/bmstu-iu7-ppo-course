using System;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.Extensions.Logging;
using Moq;
using Services.Exceptions.AuthServiceExeptions;
using Services.Models;
using Services.Models.Enums;
using Services.Services;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{
	public class AuthServiceIntegrationalTests
	{
        private readonly InMemoryDbContext _context;
        private readonly AuthService _authService;
        private readonly Mock<ILogger<AuthService>> _mockLogger = new();

        public AuthServiceIntegrationalTests()
        {
            _context = new InMemoryDbContext("AuthService");
            _authService = new AuthService(_context._userRepository, _mockLogger.Object);
        }


        [Fact]
        public async void LoginOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var login = "cherry";
            var password = "blood";
            var expectedUser = new User(users[1].Id, "cherry", "blood", UserLevel.Gold);

            var user = await _authService.Login(login, password);

            Assert.Equal(expectedUser.Id, user.Id);
            Assert.True(user.VerifyPassword(expectedUser.PasswordHash ?? ""));
            Assert.Equal(expectedUser.Login, user.Login);
            Assert.Equal(expectedUser.Level, user.Level);

        }


        [Fact]
        public async void LoginNotFoundTest()
        {
            await _context.InsertMoqUsers();
            var login = "Peter";
            var password = "blood";

            async Task<User> Result() => await _authService.Login(login, password);

            await Assert.ThrowsAsync<UserLoginNotFoundException>(Result);

        }


        [Fact]
        public async void RegisterLoginAlreadyExistsTest()
        {
            var users = await _context.InsertMoqUsers();
            var user = new User(Guid.NewGuid(), "cherry", null, UserLevel.Free);
            var password = "victim";

            async Task Result() => await _authService.Register(user, password);

            await Assert.ThrowsAsync<UserLoginAlreadyExistsException>(Result);
        }


        [Fact]
        public async void RegisterOkTest()
        {
            await _context.InsertMoqUsers();
            var user = new User(Guid.NewGuid(), "Valdemar", null, UserLevel.Free);
            var password = "kukareku";

            await _authService.Register(user, password);
            var newUser = await _context._context.Users.FindAsync(user.Id);

            Assert.NotNull(newUser);
            Assert.Equal(newUser.Login, user.Login);
            Assert.Equal(newUser.Level, user.Level);
        }
    }
}

