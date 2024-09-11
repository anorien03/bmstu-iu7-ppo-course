using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using Services.Exceptions.AuthServiceExeptions;
using Services.Models;
using Services.Models.Enums;
using Services.Services;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{

	public class UserServiceIntegrationalTests
	{
        InMemoryDbContext _context;
		UserService _userService;

		public UserServiceIntegrationalTests()
		{
			_context = new InMemoryDbContext();
			_userService = new UserService(_context._userRepository);
        }


        [Fact]
        public async void GetUserByLoginOkTest()
        {
            await _context.InsertMoqUsers();
            var login = "cherry";
            var expectedUser = new User(2, "cherry", "blood", UserLevel.Gold);

            var returnedUser = await _userService.GetUserByLoginAsync(login);

            Assert.Equal(expectedUser.Id, returnedUser.Id);
            Assert.Equal(expectedUser.PasswordHash ,returnedUser.PasswordHash);
            Assert.Equal(expectedUser.Login, returnedUser.Login);
            Assert.Equal(expectedUser.Level, returnedUser.Level);
        }


        [Fact]
        public async  void GetUserByLoginNotFoundTest()
        {
            await _context.InsertMoqUsers();
            var login = "Peter";


            var count = _context._context.Users.Count();
            async Task<User> Result() => await _userService.GetUserByLoginAsync(login);

            Assert.Equal(4, count);
            await Assert.ThrowsAsync<UserLoginNotFoundException>(Result);
        }

    }
}

