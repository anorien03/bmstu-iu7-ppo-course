using System;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IService;

namespace FinanceAcc.Controllers
{
	public class MembersPageController: Controller
	{
		private readonly IProjectService _projectService;
		private readonly IUserService _userService;
		private readonly ILogger<MembersPageController> _logger;

		public MembersPageController(IProjectService projectService, IUserService userService, ILogger<MembersPageController> logger)
		{
			_projectService = projectService;
			_userService = userService;
			_logger = logger;
		}


		public async Task<IActionResult> GetMembers(Guid projectId)
		{
			var user = HttpContext.User.Identity;
			var id = User.FindFirst("Id");

			if (user is not null && user.IsAuthenticated && id is not null)
			{
				try
				{
					var currentMember = await _projectService.GetByIdAsync(Guid.Parse(id.Value), projectId);
					if (currentMember.UserStatus != Services.Models.Enums.MemberStatus.Admin)
                    {
                        _logger.LogError($"User with id {id} doesn't have admin status in Project with id {projectId}");
                        return RedirectToAction("GetProjects", "ProjectsList");
                    }

					var model = new MembersViewModel();
					model.Members = await _projectService.GetDetailedUsersByProjectIdAsync(projectId);
                    model.ProjectId = projectId;
					return View(model);
                }
                catch (UserNotInvitedToProjectException e)
                {
                    _logger.LogInformation(e, e.Message);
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



        public async Task<IActionResult> RemoveMember(Guid projectId, Guid userId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    var currentMember = await _projectService.GetByIdAsync(Guid.Parse(id.Value), projectId);
                    if (currentMember.UserStatus != Services.Models.Enums.MemberStatus.Admin)
                    {
                        _logger.LogError($"User with id {id} doesn't have admin status in Project with id {projectId}");
                        return RedirectToAction("GetProjects", "ProjectsList");
                    }

                    await _projectService.RemoveUserFromProjectAsync(userId, projectId);
                    return RedirectToAction("GetMembers", "MembersPage", new { projectId = projectId });
                }
                catch (UserNotInvitedToProjectException e)
                {
                    _logger.LogInformation(e, e.Message);
                }
                catch (ProjectNotFoundException e)
                {
                    _logger.LogInformation(e, e.Message);
                }
                catch (UnableRemoveAdminException e)
                {
                    _logger.LogInformation(e, e.Message);
                    return RedirectToAction("GetMembers", "MembersPage", new { projectId = projectId });
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                }
            }

            return RedirectToAction("GetProjects", "ProjectsList");
        }


        [HttpGet]
        public IActionResult InviteMember(Guid projectId)
        {
            var model = new NewMemberViewModel { Login = "", ProjectId = projectId };
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> InviteMember(NewMemberViewModel model)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (ModelState.IsValid)
            {
                if (user is not null && user.IsAuthenticated && id is not null)
                {
                    try
                    {
                        var invitedUser = await _userService.GetUserByLoginAsync(model.Login);
                        await _projectService.InviteUserAsync(invitedUser.Id, model.ProjectId);
                        return RedirectToAction("GetMembers", "MembersPage", new { projectId = model.ProjectId });
                    }
                    catch (UserAlreadyInvitedException e)
                    {
                        _logger.LogInformation(e, e.Message);
                        ModelState.AddModelError("Login", "User already invited to project");
                    }

                    catch (UserLoginNotFoundException e)
                    {
                        _logger.LogInformation(e, e.Message);
                        ModelState.AddModelError("Login", e.Message);
                    }
                    catch (UserNotFoundException e)
                    {
                        _logger.LogInformation(e, e.Message);
                        ModelState.AddModelError("Login", "User not found");
                    }
                    catch (ProjectNotFoundException e)
                    {
                        _logger.LogInformation(e, e.Message);
                        return RedirectToAction("GetProjects", "ProjectsList");
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, e.Message);
                    }
                }
            }

            return View(model);
        }


    }
}

