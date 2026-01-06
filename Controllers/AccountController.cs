using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuranCompetition.Data.Users;
using QuranCompetition.Shared.ViewModels.Account;

namespace QuranCompetition.Controllers
{
    public class AccountController : BaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model,string? returnUrl)
        {
            try
            {
                returnUrl ??= Url.Content("/");

                if (ModelState.IsValid)
                {
                    var user = await _userManager.FindByNameAsync(model.Email);
                    if (user == null)
                    {
                        ModelState.AddModelError(string.Empty, "محاولة تسجيل دخول غير صحيحة.");
                        return View(model);
                    }

                    if (!user.IsActive)
                    {
                        ModelState.AddModelError(string.Empty, "هذا المستخدم غير نشط. يرجى الاتصال بمسؤول النظام.");
                        return View(model);
                    }
                    // This doesn't count login failures towards account lockout
                    // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
                    if (result.Succeeded)
                    {
                        return LocalRedirect(returnUrl);
                    }
                    if (result.IsLockedOut)
                    {
                        ModelState.AddModelError(string.Empty, "تم قفل هذا الحساب.");
                        return View(model);
                    }

                    ModelState.AddModelError(string.Empty, "محاولة تسجيل دخول غير صحيحة.");
                    return View(model);

                }
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { returnUrl }, Guid.NewGuid().ToString());
            }
            return View(model);
        }


        public async Task<IActionResult> LogOut(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToPage("./Login");
        }
    }
}
