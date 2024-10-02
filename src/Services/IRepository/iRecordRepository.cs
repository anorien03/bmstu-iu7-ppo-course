using System;
using Services.Models;

namespace Services.IRepository
{
	public interface IRecordRepository: IBaseRepository<Record>
	{
        Task<Record?> GetByIdAsync(Guid recordId);

        Task<List<Record>> GetByProjectIdAsync(Guid projectId);

        Task<List<Record>> GetByCategoryIdAsync(Guid categoryId);

        Task<int> CountAimTotalSumAsync(Aim aim);
    }
}

