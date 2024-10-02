using System;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Services.Exceptions.AimServiceExceptions;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.CategoryServiceException;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Exceptions.RecordServiceException;
using Services.IService;
using Services.Models;

namespace FinanceAcc.Controllers
{
    public class ProjectPageController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IRecordService _recordService;
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectPageController> _logger;

        public ProjectPageController(IProjectService projectService, ICategoryService categoryService, IRecordService recordService, ILogger<ProjectPageController> logger)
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
                    model.Project = await _projectService.GetByIdAsync(Guid.Parse(id.Value), projectId);
                    model.Categories = await _categoryService.GetCategoriesByProjectIdAsync(projectId);
                    model.Records = await _recordService.GetRecordsAsync(projectId, categoryId);
                    model.Members = await _projectService.GetUsersByProjectIdAsync(projectId);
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
                catch (CategoryNotFoundException e)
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


        
        public async Task<IActionResult> RemoveRecord(Guid recordId, Guid projectId)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (user is not null && user.IsAuthenticated && id is not null)
            {
                try
                {
                    await _recordService.RemoveRecordAsync(recordId);
                    return RedirectToAction("Index", "ProjectPage", new { projectId = projectId });
                }
                catch (RecordNotFoundException e)
                {
                    _logger.LogInformation(e, e.Message);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                }
            }

            return RedirectToAction("Index", "ProjectPage", new { projectId = projectId });

        }


        public async Task<IActionResult> CreateRecord(Guid projectId)
        {
            Console.WriteLine("aaassa");
            try
            {
                var model = new RecordViewModel
                {
                    Sum = 0,
                    Date = DateOnly.FromDateTime(DateTime.Today),
                    CategoryId = Guid.Empty,
                    ProjectId = projectId,
                    Categories = await _categoryService.GetCategoriesByProjectIdAsync(projectId) ?? new List<Category>(),
                    Note = null
                };
                Console.WriteLine("Get");
                Console.WriteLine($"{model.CategoryId}, {model.ProjectId}, {model.Date}");
                return View(model);
            }
            catch (ProjectNotFoundException e)
            {
                Log.Logger.Information(e, e.Message);
                return RedirectToAction("GetProjects", "ProjectsList");
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, e.Message);
            }

            return RedirectToAction("Index", "ProjectPage", new { projectId = projectId });
        }


        [HttpPost]
        public async Task<IActionResult> CreateRecord(RecordViewModel model)
        {
            var user = HttpContext.User.Identity;
            var id = User.FindFirst("Id");

            if (ModelState.IsValid)
            {
                if (user is not null && user.IsAuthenticated && id is not null)
                {
                    try
                    {
                        var record = new Record
                            (Guid.NewGuid(), Guid.Parse(id.Value), model.ProjectId, model.CategoryId, model.Sum, model.Note, model.Date);
                        await _recordService.AddRecordAsync(record);
                        return RedirectToAction("Index", "ProjectPage", new { projectId = record.ProjectId });
                    }
                    catch (UserNotFoundException e)
                    {
                        Log.Logger.Information(e, e.Message);
                        return RedirectToAction("GetProjects", "ProjectsList");
                    }
                    catch (CategoryNotFoundException e)
                    {
                        Log.Logger.Information(e, e.Message);
                        ModelState.AddModelError("CategoryId", "Please, choose category");
                    }
                    catch (InvalidDateException e)
                    {
                        Log.Logger.Information(e, e.Message);
                        ModelState.AddModelError("Date", e.Message);
                    }
                    catch (RequiredAimLimitReachedException e)
                    {
                        Log.Logger.Information(e, e.Message);
                        ModelState.AddModelError("", "You can't add the record: required aim limit has reached");
                    }
                    catch (Exception e)
                    {
                        Log.Logger.Error(e, "Data access layer error");
                        ModelState.AddModelError("", "Data access layer error");
                    }
                }
            }
            try
            {
                model.Categories = await _categoryService.GetCategoriesByProjectIdAsync(model.ProjectId);
            }
            catch(ProjectNotFoundException e)
            {
                Log.Logger.Information(e, e.Message);
                return RedirectToAction("GetProjects", "ProjectsList");
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, e.Message);
                return RedirectToAction("GetProjects", "ProjectsList");
            }

            return View(model);

        }
    }

}