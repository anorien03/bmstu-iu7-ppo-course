using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.Tests.IntegrationalTests.Services
{
	public class InMemoryDbContext
	{
        public ApplicationContext _context;

        public UserRepository _userRepository { get; }


		public InMemoryDbContext()
		{
            var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase("FinanceAccTest").Options;

            _context = new ApplicationContext(options);

            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _userRepository = new UserRepository(_context);

        }


        public async Task InsertMoqUsers()
        {
            var users = new List<UserDbModel>()
            {
                new UserDbModel(0, "ladybird", "redautumn", UserLevel.Free),
                new UserDbModel(0, "cherry", "blood", UserLevel.Gold),
                new UserDbModel(0, "nastyrat", "gypsy", UserLevel.Silver),
                new UserDbModel(0, "anorien", "12345", UserLevel.Gold)
            };

            _context.Users.AddRange(users);
            await _context.SaveChangesAsync();
        }
	}
}

