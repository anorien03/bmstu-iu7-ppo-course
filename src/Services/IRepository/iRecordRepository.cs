using System;
using System.Linq.Expressions;
using Services.Models;

namespace Services.IRepository
{
	public interface IRecordRepository: IBaseRepository<Record>
	{
        Task<Record?> GetByIdAsync(Guid recordId);

        Task<List<Record>> GetByProjectIdAsync(Guid projectId);

        Task<List<Record>> GetByCategoryIdAsync(Guid categoryId);
    }
}

