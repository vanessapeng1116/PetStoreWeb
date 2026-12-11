using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetStoreWeb.Models;
using PetStoreWeb.Services;

namespace PetStoreWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IContactVerificationService _verificationService;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IContactVerificationService verificationService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _verificationService = verificationService;
        }

        private string NormalizeReturnUrl(string? returnUrl)
            => (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) ? returnUrl : Url.Content("~/");

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register(string? returnUrl = null)
        {
            return View(new RegisterViewModel
            {
                ReturnUrl = NormalizeReturnUrl(returnUrl)
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);

            var email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            var phone = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();

            if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(phone))
            {
                ModelState.AddModelError(string.Empty, "請至少填寫「電子郵件」或「手機號碼」其中一項。");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!string.IsNullOrEmpty(email))
            {
                var existingByEmail = await _userManager.FindByEmailAsync(email);
                if (existingByEmail != null)
                {
                    ModelState.AddModelError(nameof(model.Email), "此電子郵件已被註冊。");
                    return View(model);
                }
            }

            if (!string.IsNullOrEmpty(phone))
            {
                var existingByPhone = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
                if (existingByPhone != null)
                {
                    ModelState.AddModelError(nameof(model.PhoneNumber), "此手機號碼已被註冊。");
                    return View(model);
                }
            }

            var userName = !string.IsNullOrEmpty(email) ? email : phone!;
            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                PhoneNumber = phone,
                DisplayName = string.IsNullOrWhiteSpace(model.DisplayName) ? userName : model.DisplayName.Trim(),
                EmailConfirmed = false,
                PhoneNumberConfirmed = false
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            var channel = !string.IsNullOrEmpty(email) ? VerificationChannel.Email : VerificationChannel.Phone;
            var destination = channel == VerificationChannel.Email ? email! : phone!;
            _verificationService.GenerateAndSendCode(channel, destination);

            return RedirectToAction(nameof(VerifyContact), new
            {
                userId = user.Id,
                channel = channel.ToString(),
                destination,
                returnUrl = model.ReturnUrl
            });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyContact(string userId, string channel, string destination, string? returnUrl = null)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrWhiteSpace(destination))
            {
                return RedirectToAction(nameof(Register));
            }

            var normalizedChannel = string.Equals(channel, "Phone", StringComparison.OrdinalIgnoreCase) ? "Phone" : "Email";

            return View(new VerifyContactViewModel
            {
                UserId = user.Id,
                Channel = normalizedChannel,
                Destination = destination,
                ReturnUrl = NormalizeReturnUrl(returnUrl)
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyContact(VerifyContactViewModel model)
        {
            model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "找不到對應的帳號，請重新註冊。");
                return View(model);
            }

            var enumChannel = string.Equals(model.Channel, "Phone", StringComparison.OrdinalIgnoreCase)
                ? VerificationChannel.Phone
                : VerificationChannel.Email;

            var valid = _verificationService.VerifyCode(enumChannel, model.Destination, model.Code);
            if (!valid)
            {
                ModelState.AddModelError(nameof(model.Code), "驗證碼錯誤或已逾時（10 分鐘有效），請重新輸入或重發。");
                return View(model);
            }

            if (enumChannel == VerificationChannel.Email)
            {
                user.EmailConfirmed = true;
            }
            else
            {
                user.PhoneNumberConfirmed = true;
            }

            await _userManager.UpdateAsync(user);
            await _signInManager.SignInAsync(user, isPersistent: false);

            return LocalRedirect(model.ReturnUrl);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendVerificationCode(string userId, string channel, string destination, string? returnUrl = null)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrWhiteSpace(destination))
            {
                return RedirectToAction(nameof(Register));
            }

            var enumChannel = string.Equals(channel, "Phone", StringComparison.OrdinalIgnoreCase)
                ? VerificationChannel.Phone
                : VerificationChannel.Email;

            _verificationService.GenerateAndSendCode(enumChannel, destination);
            TempData["VerifyStatusMessage"] = "已重新發送新的 6 位數驗證碼，請查看終端機輸出。";

            return RedirectToAction(nameof(VerifyContact), new
            {
                userId = user.Id,
                channel = enumChannel.ToString(),
                destination,
                returnUrl = NormalizeReturnUrl(returnUrl)
            });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel
            {
                ReturnUrl = NormalizeReturnUrl(returnUrl)
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var input = model.Account.Trim();
            ApplicationUser? user = input.Contains('@')
                ? await _userManager.FindByEmailAsync(input)
                : await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == input);

            if (user == null && !input.Contains('@'))
            {
                user = await _userManager.FindByEmailAsync(input);
            }

            if (user == null || string.IsNullOrWhiteSpace(user.UserName))
            {
                ModelState.AddModelError(string.Empty, "帳號或密碼錯誤。");
                return View(model);
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!passwordValid)
            {
                ModelState.AddModelError(string.Empty, "帳號或密碼錯誤。");
                return View(model);
            }

            var isContactVerified = user.EmailConfirmed || user.PhoneNumberConfirmed;
            if (!isContactVerified)
            {
                var channel = !string.IsNullOrWhiteSpace(user.Email) ? "Email" : "Phone";
                var destination = channel == "Email" ? user.Email! : (user.PhoneNumber ?? user.UserName);

                ViewBag.UnverifiedUserId = user.Id;
                ViewBag.UnverifiedChannel = channel;
                ViewBag.UnverifiedDestination = destination;
                ModelState.AddModelError(string.Empty, "您的帳號尚未完成驗證，請點擊下方按鈕重新發送驗證碼。");
                return View(model);
            }

            await _signInManager.SignInAsync(user, model.RememberMe);
            return LocalRedirect(model.ReturnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl = NormalizeReturnUrl(returnUrl);

            if (remoteError != null) return Redirect(returnUrl);

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null) return Redirect(returnUrl);

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded) return LocalRedirect(returnUrl);

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);

            if (email != null)
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser { UserName = email, Email = email, DisplayName = name, EmailConfirmed = true };
                    var createResult = await _userManager.CreateAsync(user);
                    if (!createResult.Succeeded) return Redirect(returnUrl);
                }

                await _userManager.AddLoginAsync(user, info);
                await _signInManager.SignInAsync(user, isPersistent: false);
            }

            return LocalRedirect(returnUrl);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
