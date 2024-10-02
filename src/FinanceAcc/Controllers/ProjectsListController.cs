using System;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IService;
using Services.Models;
using Services.Models.Enums;

namespace FinanceAcc.Controllers
{
	public class ProjectsListController: Controller
	{
        private readonly IProjectService _projectService;
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;
        private readonly ILogger<ProjectsListController> _logger;
        public ProjectsListController(IProjectService projectService, IUserService userService, ILogger<ProjectsListController> logger, ICategoryService categoryService)
        {
            _projectService = projectService;
            _userService = userService;
            _categoryService = categoryService;
            _logger = logger;
        }



        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var model = new ProjectsListViewModel();
            if (TempData["Message"] is not null)
            {
                model.message = JsonConvert.DeserializeObject<KeyValuePair<Guid, string>>(TempData["Message"].ToString());
            }

            var user = HttpContext.User;
            var id = user.FindFirst("Id");
            if (user.Identity is not null && user.Identity.IsAuthenticated && id is not null)
            {
                try
                {
                    Guid.Parse(id.Value);
                    var projects = await _projectService.GetProjectsByUserIdAsync(Guid.Parse(id.Value));
                    model.projects = projects ?? new List<ProjectDetailed>();
                    return View(model);
                }
                catch (UserNotFoundException e)
                {
                    Log.Logger.Information(e, e.Message);
                }
                catch (Exception e)
                {
                    Log.Logger.Information(e, e.Message);
                    ModelState.AddModelError("", "Data Access layer");
                }
            }

            model.projects = new List<ProjectDetailed>();
            return View(model);
            
        }


        public async Task<IActionResult> AcceptInvitation(Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            KeyValuePair<Guid, string> message = new KeyValuePair<Guid, string>();

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var invitedUser = await _userService.GetUserByIdAsync(Guid.Parse(id.Value));
                    await _projectService.AcceptInvitingAsync(invitedUser, projectId);
                    return RedirectToAction("GetProjects", "ProjectsList");
                }
                catch (UserNotInvitedToProjectException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You are not invited to project");
                }
                catch (UserHasAlreadyJoinedException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You have already joined the project");
                }
                catch (UserLevelLimitReachedException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You have reached the limit of joining projects");
                }
                catch (Exception e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "Data access layer");
                }
            }

            TempData["Message"] = JsonConvert.SerializeObject(message);
            return RedirectToAction("GetProjects", "ProjectsList");

        }



        public async Task<IActionResult> RefuseInvitation(Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            KeyValuePair<Guid, string> message = new KeyValuePair<Guid, string>();

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var uId = Guid.Parse(id.Value);
                    await _projectService.RefuseInvitingAsync(uId, projectId);
                    return RedirectToAction("GetProjects", "ProjectsList");
                }
                catch (UserNotInvitedToProjectException e)
                {
                    _logger.LogInformation(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You are not invited to project");
                }
                catch (UserHasAlreadyJoinedException e)
                {
                    _logger.LogInformation(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You have already joined the project");
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "Data access layer");
                }
            }

            TempData["Message"] = JsonConvert.SerializeObject(message);
            return RedirectToAction("GetProjects", "ProjectsList");

        }


        public async Task<IActionResult> QuitProject(Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            KeyValuePair<Guid, string> message = new KeyValuePair<Guid, string>();

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var uId = Guid.Parse(id.Value);
                    await _projectService.RemoveUserFromProjectAsync(uId, projectId);
                    return RedirectToAction("GetProjects", "ProjectsList");
                }
                catch (UserNotInvitedToProjectException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You are not invited to project");
                }
                catch (UnableRemoveAdminException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You can't quit the project");
                }
                catch (Exception e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "Data access layer");
                }
            }

            TempData["Message"] = JsonConvert.SerializeObject(message);
            return RedirectToAction("GetProjects", "ProjectsList");

        }


        public async Task<IActionResult> DeleteProject(Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            KeyValuePair<Guid, string> message = new KeyValuePair<Guid, string>();

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var uId = Guid.Parse(id.Value);
                    await _projectService.DeleteProjectAsync(uId, projectId);
                    return RedirectToAction("GetProjects", "ProjectsList");
                }
                catch (UserNotInvitedToProjectException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You are not invited to project");
                }
                catch (AccessDeniedException e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "You can't delete the project");
                }
                catch (Exception e)
                {
                    Log.Logger.Information(e, e.Message);
                    message = new KeyValuePair<Guid, string>(projectId, "Data access layer");
                }
            }

            TempData["Message"] = JsonConvert.SerializeObject(message);
            return RedirectToAction("GetProjects", "ProjectsList");

        }


        [HttpGet]
        public IActionResult CreateProject()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject(ProjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = HttpContext.User.Identity;
                var id = User.FindFirst("Id");
                var project = new Project(Guid.NewGuid(), model.Name);


                if (user is not null && user.IsAuthenticated && id is not null)
                {
                    try
                    {
                        var currentdUser = await _userService.GetUserByIdAsync(Guid.Parse(id.Value));
                        await _projectService.CreateProjectAsync(currentdUser, project);
                        await _categoryService.AddCategoriesToProjectAsync(project.Id);
                        return RedirectToAction("GetProjects", "ProjectsList");
                    }
                    catch (UserLevelLimitReachedException e)
                    {
                        Log.Logger.Information(e, e.Message);
                        ModelState.AddModelError("", "You have reached the limit of owning projects");
                    }
                    catch (Exception e)
                    {
                        Log.Logger.Information(e, e.Message);
                        ModelState.AddModelError("", "Data access layer");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "You need to log in at first");
                }
            }

            return View(model);

        }

    }
}

