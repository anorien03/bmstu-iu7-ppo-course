using System;
using Services.Models;

namespace Services.IRepository
{
	public interface IAimRepository: IBaseRepository<Aim>
	{
		Task<Aim?> GetByIdAsync(Guid id);

		Task<List<Aim>> GetByProjectIdAsync(Guid projectId);

		Task<int> CountTotalSumAsync(Aim aim);
		
	}
}

