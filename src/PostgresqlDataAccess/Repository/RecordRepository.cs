using System;
using System.Linq;
using System.Linq.Expressions;
using DataAccess.DatabaseContext;
using DataAccess.DbModels;
using DataAccess.DbModels.DbModelConverters;
using Microsoft.EntityFrameworkCore;
using Services.IRepository;
using Services.Models;

namespace DataAccess.Postgresql.Repository
{
	public class RecordRepository: IRecordRepository
    {
        private readonly ApplicationContext _context;
        public RecordRepository(ApplicationContext context)
        {
            _context = context;
		}


        public async Task AddAsync(Record entity)
        {
            var recordDb = RecordConverter.ConvertToDbModel(entity);
            await _context.Records.AddAsync(recordDb);
            await _context.SaveChangesAsync();
        }


        public async Task<List<Record>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _context.Records.Where(u => u.CategoryId == categoryId)
            .Select(u => RecordConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }


        public async Task<Record?> GetByIdAsync(Guid recordId)
        {
            var record = await _context.Records.FindAsync(recordId);
            return record != null ? RecordConverter.ConvertFromDbModel(record) : null;
        }


        public async Task<List<Record>> GetByProjectIdAsync(Guid projectId)
        {
            return await _context.Records.Where(u => u.ProjectId == projectId)
            .Select(u => RecordConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }


        public async Task RemoveAsync(Guid id)
        {
            var record = await _context.Records.FindAsync(id);
            if (record != null) {
                _context.Records.Remove(record);
                await _context.SaveChangesAsync();
            }
        }


        public async Task UpdateAsync(Record entity)
        {
            var record = await _context.Records.FindAsync(entity.Id);
            if (record != null)
            {
                record.Sum = entity.Sum;
                record.Note = entity.Note;
                record.Date = entity.Date;
                record.UserId = entity.UserId;
                record.CategoryId = entity.CategoryId;

                await _context.SaveChangesAsync();
            }
        }


        public async Task<int> CountAimTotalSumAsync(Aim aim)
        {
            return (await _context.Records.Where(
                u => u.ProjectId == aim.ProjectId && u.Date <= aim.End && u.Date >= aim.Start).ToListAsync()).Sum(u => u.Sum);
        }
    }
}
