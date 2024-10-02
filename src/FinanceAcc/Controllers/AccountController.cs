using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.IService;
using Services.Models;
using Services.Models.Enums;
using Microsoft.AspNetCore.Authentication;
using FinanceAcc.ViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Services.Exceptions.AuthServiceExeptions;
using Serilog;

namespace FinanceAcc.Controllers
{
	public class AccountController: Controller
	{
		private readonly IAuthService _authService;
        private readonly ILogger<AccountController> _logger;


		public AccountController(IAuthService authService, ILogger<AccountController> logger)
		{
			_authService = authService;
            _logger = logger;
		}


		[HttpGet]
		public IActionResult Login()
		{
			return View();
		}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _authService.Login(model.Login, model.Password);

                    var claims = new List<Claim> {
                    new Claim("Id", user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim("Level", user.Level.ToString())};

                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    _logger.LogInformation($"User with login {user.Login} has logged in");
                    return RedirectToAction("GetProjects", "ProjectsList");
                }

                catch (UserLoginNotFoundException e)
                {
                    _logger.LogInformation(e, e.Message);
                    ModelState.AddModelError("", e.Message);
                }
                catch (IncorrectPasswordException e)
                {
                    _logger.LogInformation(e, e.Message);
                    ModelState.AddModelError("", e.Message);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Data access layer error");
                    ModelState.AddModelError("", "Data access layer error");
                }
            }
            return View(model);
        }



        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    UserLevel level = (UserLevel)new Random().Next(0, 3);
                    var newUser = new User(Guid.NewGuid(), model.Login, null, level);
                    await _authService.Register(newUser, model.Password);


                    var user = await _authService.Login(model.Login, model.Password);
                    var claims = new List<Claim> {
                    new Claim("Id", user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim("Level", user.Level.ToString())};

                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    _logger.LogInformation($"User with login {user.Login} has signed up");
                    return RedirectToAction("GetProjects", "ProjectsList");
                }

                catch (UserLoginAlreadyExistsException e)
                {
                    Log.Logger.Information(e, e.Message);
                    ModelState.AddModelError("", e.Message);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Data access layer error");
                    ModelState.AddModelError("", "Data access layer error");
                }
            }
            return View(model);
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("GetProjects", "ProjectsList");
        }


    }
}

