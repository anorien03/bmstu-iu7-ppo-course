using System;
using System.Threading.Tasks;
using Services.Models;

namespace Services.IRepository
{
	public interface IUserRepository: IBaseRepository<User>
    {
        Task<User?> GetByLoginAsync(string login);

        Task<User?> GetByIdAsync(Guid id);
    }
}

