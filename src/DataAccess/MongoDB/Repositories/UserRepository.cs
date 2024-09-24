using System;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.MongoDB.DatabaseContext;
using MongoDB.Driver;
using Services.IRepository;
using Services.Models;
using static MongoDB.Driver.WriteConcern;

namespace DataAccess.MongoDB.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MongoContext _context;
        private readonly IMongoCollection<UserDbModel> _usersCollection;
        

        public UserRepository(MongoContext context)
        {
            _context = context;
            _usersCollection = _context.GetUsersCollection();
        }

        public async Task<int> AddAsync(User entity)
        {
            var next_id = 1;
            var tmp = _usersCollection.Find(_ => true).ToList();
            if (tmp.Count > 0)
                next_id = tmp.Select(x => x.Id).Max() + 1;


            var userDb = UserConverter.ConvertToDbModel(entity);
            userDb.Id = next_id;
            await _usersCollection.InsertOneAsync(userDb);
            return userDb.Id;
        }


        public async Task<User?> GetByIdAsync(int id)
        {
            var user = (await _usersCollection.FindAsync(u => u.Id == id)).FirstOrDefault();
            return user != null ? UserConverter.ConvertFromDbModel(user) : null;
        }


        public async Task<User?> GetByLoginAsync(string login)
        {
            var user = (await _usersCollection.FindAsync(u => u.Login == login)).FirstOrDefault();
            return user != null ? UserConverter.ConvertFromDbModel(user) : null;
        }


        public async Task RemoveAsync(int id)
        {
            await _usersCollection.DeleteOneAsync(u => u.Id == id);
        }


        public async Task UpdateAsync(User entity)
        {
            var filter = Builders<UserDbModel>.Filter.Eq(u => u.Id, entity.Id);
            var update = Builders<UserDbModel>.Update
                .Set(u => u.Login, entity.Login)
                .Set(u => u.Password, entity.PasswordHash)
                .Set(u => u.Level, entity.Level);
            await _usersCollection.UpdateOneAsync(filter, update);
        }
    }

}
