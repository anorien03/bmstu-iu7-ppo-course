using System;
namespace Services.IRepository
{
	public interface IBaseRepository<T>
	{
		Task<int> AddAsync(T entity);

        Task UpdateAsync(T entity);

        Task RemoveAsync(int id);
	}
}

