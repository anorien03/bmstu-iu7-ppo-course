using System;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Services.Exceptions.AimServiceExceptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IService;
using Services.Models;
using Services.Services;

namespace FinanceAcc.Controllers
{
	public class AimsPageController: Controller
	{
        private readonly IAimService _aimService;
        private readonly ILogger<AimsPageController> _logger;

        public AimsPageController(IAimService aimService, ILogger<AimsPageController> logger)
        {
            _aimService = aimService;
            _logger = logger;
        }


        public async Task<IActionResult> GetAims(Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var model = new AimsViewModel();
                    model.Aims = await _aimService.GetAimsByProjectIdAsync(projectId);
                    model.ProjectId = projectId;
                    return View(model);
                }
                catch (ProjectNotFoundException e)
                {
                    _logger.LogInformation(e, e.Message);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                }
            }

            return RedirectToAction("GetProjects", "ProjectsList");
        }



        public async Task<IActionResult> RemoveAim(Guid projectId, Guid aimId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {

                    await _aimService.RemoveAimAsync(aimId);
                    return RedirectToAction("GetAims", "AimsPage", new { projectId = projectId });
                }
                catch (AimNotFoundException e)
                {
                    _logger.LogInformation(e, e.Message);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                }
            }

            return RedirectToAction("GetAims", "AimsPage", new { projectId = projectId });
        }
    }
}

