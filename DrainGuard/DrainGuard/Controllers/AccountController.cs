using DrainGuard.Models;
using DrainGuard.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DrainGuard.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToRoleDashboard();

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or inactive account.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login credentials.");
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return await RedirectToRoleDashboardAsync(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemoLogin(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.IsSampleData || !user.IsActive)
            {
                TempData["Error"] = "Sample account not found.";
                return RedirectToAction(nameof(Login));
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["Success"] = $"Signed in as sample {user.RoleName}: {user.FullName}";
            return await RedirectToRoleDashboardAsync(user);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToRoleDashboard();

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                RoleName = AppRoles.Citizen,
                IsActive = true,
                IsSampleData = false,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, AppRoles.Citizen);
            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["Success"] = "Welcome to DrainGuard BD! Your citizen account is ready.";
            return RedirectToAction("Dashboard", "Report");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectToRoleDashboard()
        {
            if (User.IsInRole(AppRoles.Admin)) return RedirectToAction("Dashboard", "Admin");
            if (User.IsInRole(AppRoles.Supervisor)) return RedirectToAction("Dashboard", "Supervisor");
            if (User.IsInRole(AppRoles.Cleaner)) return RedirectToAction("Dashboard", "Cleaner");
            return RedirectToAction("Dashboard", "Report");
        }

        private async Task<IActionResult> RedirectToRoleDashboardAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains(AppRoles.Admin)) return RedirectToAction("Dashboard", "Admin");
            if (roles.Contains(AppRoles.Supervisor)) return RedirectToAction("Dashboard", "Supervisor");
            if (roles.Contains(AppRoles.Cleaner)) return RedirectToAction("Dashboard", "Cleaner");
            return RedirectToAction("Dashboard", "Report");
        }
    }
}
