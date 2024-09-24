using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Postgresql.Repository
{
	public class UserRepository: IUserRepository
	{
        private readonly ApplicationContext _context;
		public UserRepository(ApplicationContext context)
		{
            _context = context;
		}


        public async Task<int> AddAsync(User entity)
        {
            var userDb = UserConverter.ConvertToDbModel(entity);
            await _context.Users.AddAsync(userDb);
            await _context.SaveChangesAsync();
            return userDb.Id;
        }


        public async Task<User?> GetByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user != null ? UserConverter.ConvertFromDbModel(user) : null;
        }


        public async Task<User?> GetByLoginAsync(string login)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == login);
            return user != null ? UserConverter.ConvertFromDbModel(user) : null;
        }


        public async Task RemoveAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(User entity)
        {
            var user = await _context.Users.FindAsync(entity.Id);

            if (user != null)
            {
                user.Login = entity.Login;
                user.Password = entity.PasswordHash ?? "";
                user.Level = entity.Level;

                await _context.SaveChangesAsync();
            }
        }
    }
}

