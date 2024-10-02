using System;
using Services.Models;

namespace Services.IService
{
	public interface IAimService
	{
        Task AddAimAsync(Aim aim);

        Task RemoveAimAsync(Guid aimId);

        Task<List<Aim>> GetAimsByProjectIdAsync(Guid projectId);

    }
}

