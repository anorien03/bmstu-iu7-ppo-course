using System;
using DataAccess.DatabaseContext;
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
            var users = new List<User>()
            {
                new User(0, "ladybird", "redautumn", UserLevel.Free),
                new User(0, "cherry", "blood", UserLevel.Gold),
                new User(0, "nastyrat", "gypsy", UserLevel.Silver),
                new User(0, "anorien", "12345", UserLevel.Gold)
            };

            foreach (var user in users) {
                await _userRepository.AddAsync(user);
            }
            
        }
	}
}

