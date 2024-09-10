using System;
using DataAccess.DatabaseContext;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Repository
{
	public class UserRepository: IUserRepository
	{
        private readonly ApplicationContext _context;
		public UserRepository(ApplicationContext context)
		{
            _context = context;
		}


        public async Task AddAsync(User entity)
        {
            var userDb = UserConverter.ConvertToDbModel(entity);
            await _context.Users.AddAsync(userDb);
            await _context.SaveChangesAsync();
        }


        public async Task<User> GetByIdAsync(int id)
        {
            var user = await _context.Users.FirstAsync(u => u.Id == id);
            return UserConverter.ConvertFromDbModel(user);
        }


        public async Task<User> GetByLoginAsync(string login)
        {
            var user = await _context.Users.FirstAsync(u => u.Login == login);
            return UserConverter.ConvertFromDbModel(user);
        }


        public async Task RemoveAsync(int id)
        {
            var user = await _context.Users.FirstAsync(u => u.Id == id);
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(User entity)
        {
            var user = await _context.Users.FirstAsync(u => u.Id == entity.Id);

            user.Login = entity.Login;
            user.Password = entity.PasswordHash ?? "";
            user.Level = entity.Level;

            await _context.SaveChangesAsync();

        }
    }
}

