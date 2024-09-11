using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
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
            .UseInMemoryDatabase("FinanceAccTest").ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning)).Options;

            _context = new ApplicationContext(options);

            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _userRepository = new UserRepository(_context);

        }


        public async Task InsertMoqUsers()
        {
            var users = new List<UserDbModel>()
            {
                new UserDbModel(1, "ladybird", "redautumn", UserLevel.Free),
                new UserDbModel(2, "cherry", "blood", UserLevel.Gold),
                new UserDbModel(3, "nastyrat", "gypsy", UserLevel.Silver),
                new UserDbModel(4, "anorien", "12345", UserLevel.Gold)
            };

            _context.Users.AddRange(users);
            await _context.SaveChangesAsync();
        }
	}
}

