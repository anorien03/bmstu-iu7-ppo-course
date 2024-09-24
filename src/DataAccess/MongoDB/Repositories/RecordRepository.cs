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



        public async Task<int> AddAsync(Record entity)
        {
            var next_id = 1;
            var tmp = _recordsCollection.Find(_ => true).ToList();
            if (tmp.Count > 0)
                next_id = tmp.Select(x => x.Id).Max() + 1;


            var recordDb = RecordConverter.ConvertToDbModel(entity);
            recordDb.Id = next_id;
            await _recordsCollection.InsertOneAsync(recordDb);
            return recordDb.Id;
        }


        public async Task<List<Record>> GetByCategoryIdAsync(int categoryId)
        {
            return (await _recordsCollection.FindAsync(u => u.CategoryId == categoryId)).ToList()
            .Select(RecordConverter.ConvertFromDbModel)
            .ToList();
        }


        public async Task<Record?> GetByIdAsync(int recordId)
        {
            var record = (await _recordsCollection.FindAsync(r => r.Id == recordId)).FirstOrDefault();
            return record != null ? RecordConverter.ConvertFromDbModel(record) : null;
        }


        public async Task<List<Record>> GetByProjectIdAsync(int projectId)
        {
            return (await _recordsCollection.FindAsync(u => u.ProjectId == projectId)).ToList()
            .Select(RecordConverter.ConvertFromDbModel)
            .ToList();
        }


        public async Task RemoveAsync(int id)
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

