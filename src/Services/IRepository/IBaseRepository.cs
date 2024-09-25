using System;
namespace Services.IRepository
{
	public interface IBaseRepository<T>
	{
		Task AddAsync(T entity);

        Task UpdateAsync(T entity);

        Task RemoveAsync(Guid id);
	}
}

