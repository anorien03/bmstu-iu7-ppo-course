using System;
using System.Linq.Expressions;
using Services.Models;

namespace Services.IRepository
{
	public interface IRecordRepository: IBaseRepository<Record>
	{
        Task<Record?> GetByIdAsync(int recordId);

        Task<List<Record>> GetByProjectIdAsync(int projectId);

        Task<List<Record>> GetByCategoryIdAsync(int categoryId);
    }
}

