using System;
using Services.Models;
using Services.Models.Enums;
using Services.Services;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{
	public class AuthServiceIntegrationalTests
	{
        InMemoryDbContext _context;
        AuthService _authService;

        public AuthServiceIntegrationalTests()
        {
            _context = new InMemoryDbContext();
            _authService = new AuthService(_context._userRepository);
        }


        [Fact]
        public async void LoginOkTest()
        {
            await _context.InsertMoqUsers();
            var login = "cherry";
            var password = "blood";
            var expectedUser = new User(2, "cherry", "blood", UserLevel.Gold);

            var user = await _authService.Login(login, password);

            Assert.Equal(user.Login, expectedUser.Login);
            Assert.Equal(user.PasswordHash, expectedUser.PasswordHash);

        }
    }
}

