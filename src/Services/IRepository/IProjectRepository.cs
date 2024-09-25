using System;
using Services.Models;

namespace Services.IRepository
{
	public interface IProjectRepository: IBaseRepository<Project>
    {
        Task<Project?> GetByIdAsync(Guid id);
    }
}
