using System;
using DataAccess.DbModels;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using Services.Models;

namespace DataAccess.MongoDB.DatabaseContext
{
	public class MongoContext
	{
        private IMongoDatabase _database { get; set; }


        public MongoContext(IMongoClient mongoClient, IConfiguration configuration)
        {

            _database = mongoClient.GetDatabase(configuration.GetSection("MongoDb").GetSection("DatabaseName").Value);
        }


        public IMongoCollection<UserDbModel> GetUsersCollection()
        {
            return _database.GetCollection<UserDbModel>("users");
        }


        public IMongoCollection<ProjectDbModel> GetProjectsCollection()
        {
            return _database.GetCollection<ProjectDbModel>("projects");
        }


        public IMongoCollection<ProjectMemberDbModel> GetProjectMembersCollection()
        {
            return _database.GetCollection<ProjectMemberDbModel>("project_members");
        }


        public IMongoCollection<CategoryDbModel> GetCategoriesCollection()
        {
            return _database.GetCollection<CategoryDbModel>("categories");
        }


        public IMongoCollection<RecordDbModel> GetRecordsCollection()
        {
            return _database.GetCollection<RecordDbModel>("records");
        }

    }
}

