using System;
using System.Linq.Expressions;
using Services.Models;

namespace Services.IService
{
	public interface IRecordService
	{
        Task<List<Record>> GetRecordsAsync(Guid projectId, Guid? categoryId);

        Task AddRecordAsync(Record record);

        Task RemoveRecordAsync(Guid recordId);
    }
}

