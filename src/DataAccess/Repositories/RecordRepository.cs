using System;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using DataAccess.MongoDB.DatabaseContext;
using MongoDB.Driver;
using Services.IRepository;
using Services.Models;

namespace DataAccess.MongoDB.Repositories
{
	public class RecordRepository: IRecordRepository
    {
        private readonly MongoContext _context;
        private readonly IMongoCollection<RecordDbModel> _recordsCollection;

        public RecordRepository(MongoContext context)
        {
            _context = context;
            _recordsCollection = _context.GetRecordsCollection();
        }



        public async Task AddAsync(Record entity)
        {
            var recordDb = RecordConverter.ConvertToDbModel(entity);
            await _recordsCollection.InsertOneAsync(recordDb);
        }

        public Task<int> CountAimTotalSumAsync(Aim aim)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Record>> GetByCategoryIdAsync(Guid categoryId)
        {
            return (await _recordsCollection.FindAsync(u => u.CategoryId == categoryId)).ToList()
            .Select(RecordConverter.ConvertFromDbModel)
            .ToList();
        }


        public async Task<Record?> GetByIdAsync(Guid recordId)
        {
            var record = (await _recordsCollection.FindAsync(r => r.Id == recordId)).FirstOrDefault();
            return record != null ? RecordConverter.ConvertFromDbModel(record) : null;
        }


        public async Task<List<Record>> GetByProjectIdAsync(Guid projectId)
        {
            return (await _recordsCollection.FindAsync(u => u.ProjectId == projectId)).ToList()
            .Select(RecordConverter.ConvertFromDbModel)
            .ToList();
        }


        public async Task RemoveAsync(Guid id)
        {
            await _recordsCollection.DeleteOneAsync(r => r.Id == id);
        }


        public async Task UpdateAsync(Record entity)
        {
            var filter = Builders<RecordDbModel>.Filter.Eq(u => u.Id, entity.Id);
            var update = Builders<RecordDbModel>.Update
                .Set(u => u.UserId, entity.UserId)
                .Set(u => u.CategoryId, entity.CategoryId)
                .Set(u => u.Sum, entity.Sum)
                .Set(u => u.Note, entity.Note)
                .Set(u => u.Date, entity.Date);
            await _recordsCollection.UpdateOneAsync(filter, update);
        }
    }
}

