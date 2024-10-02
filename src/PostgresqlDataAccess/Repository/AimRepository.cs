using System;
using System.Net.NetworkInformation;
using DataAccess.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using PostgresqlDataAccess.DbModels.DbModelConverters;
using Services.IRepository;
using Services.Models;

namespace PostgresqlDataAccess.Repository
{
	public class AimRepository: IAimRepository
	{
        private readonly ApplicationContext _context;
        public AimRepository(ApplicationContext context)
        {
            _context = context;
        }


        public async Task AddAsync(Aim entity)
        {
            var aimDb = AimConverter.ConvertToDbModel(entity);
            await _context.Aims.AddAsync(aimDb);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountTotalSumAsync(Aim aim)
        {
            return (await _context.Records.Where(
                u => u.ProjectId == aim.ProjectId && u.Date <= aim.End  && u.Date >= aim.Start).ToListAsync()).Sum(u=>u.Sum);
        }

        public async Task<Aim?> GetByIdAsync(Guid id)
        {
            var aim = await _context.Aims.FindAsync(id);
            return aim != null ? AimConverter.ConvertFromDbModel(aim) : null;
        }

        public async Task<List<Aim>> GetByProjectIdAsync(Guid projectId)
        {
            return await _context.Aims.Where(u => u.ProjectId == projectId)
            .Select(u => AimConverter.ConvertFromDbModel(u))
            .ToListAsync();
        }

        public async Task RemoveAsync(Guid id)
        {
            var aim = await _context.Aims.FindAsync(id);
            if (aim != null)
            {
                _context.Aims.Remove(aim);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Aim entity)
        {
            var aim = await _context.Aims.FindAsync(entity.Id);
            if (aim != null)
            {
                aim.ProjectId = entity.ProjectId;
                aim.Start = entity.Start;
                aim.End = entity.End;
                aim.Limit = entity.Limit;

                await _context.SaveChangesAsync();
            }
        }
    }
}

