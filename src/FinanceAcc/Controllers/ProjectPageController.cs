using System;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IService;

namespace FinanceAcc.Controllers
{
    public class ProjectPageController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IRecordService _recordService;
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectsListController> _logger;

        public ProjectPageController(IProjectService projectService, ICategoryService categoryService, IRecordService recordService, ILogger<ProjectsListController> logger)
        {
            _projectService = projectService;
            _categoryService = categoryService;
            _recordService = recordService;
            _logger = logger;
        }


        [HttpGet]
        public async Task<IActionResult> Index(Guid projectId, Guid? categoryId)
        {
            var model = new ProjectPageViewModel();

            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    model.project = await _projectService.GetByIdAsync(Guid.Parse(id.Value), projectId);
                    model.categories = await _categoryService.GetCategoriesByProjectIdAsync(projectId);
                    model.records = await _recordService.GetRecordsAsync(projectId, categoryId);
                    model.members = await _projectService.GetUsersByProjectIdAsync(projectId);
                    return View(model);
                }
                catch (UserNotInvitedToProjectException e)
                {
                    Log.Logger.Information(e, e.Message);
                }
                catch (ProjectNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                }
                catch (CategoryNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                }
                catch (Exception e)
                {
                    Log.Logger.Information(e, e.Message);
                }
            }

            return RedirectToAction("GetProjects", "ProjectsList");
        }
    }

}