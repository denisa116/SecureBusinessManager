using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureBusinessManager.Data;
using SecureBusinessManager.Models;
using SecureBusinessManager.Services;

namespace SecureBusinessManager.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly PasswordService passwordService;

        public AuthController(ApplicationDbContext context, PasswordService passwordService)
        {
            this.context = context;
            this.passwordService = passwordService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await context.AppUsers
                .FirstOrDefaultAsync(user => user.Username == model.Username);

            if (user == null)
            {
                await AddSecurityLog(
                    model.Username,
                    "Login eșuat",
                    "A fost încercată autentificarea cu un utilizator inexistent.",
                    "Mediu"
                );

                ModelState.AddModelError(string.Empty, "Datele de autentificare sunt incorecte.");
                return View(model);
            }

            if (!user.IsActive)
            {
                await AddSecurityLog(
                    user.Username,
                    "Login blocat",
                    "A fost încercată autentificarea pe un cont blocat.",
                    "Ridicat"
                );

                ModelState.AddModelError(string.Empty, "Datele de autentificare sunt incorecte.");
                return View(model);
            }

            var isPasswordValid = passwordService.VerifyPassword(model.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                user.FailedLoginAttempts += 1;
                user.LastFailedLoginAt = DateTime.Now;

                await AddSecurityLog(
                    user.Username,
                    "Login eșuat",
                    $"Parolă incorectă. Încercarea numărul {user.FailedLoginAttempts}.",
                    user.FailedLoginAttempts >= 3 ? "Ridicat" : "Mediu"
                );

                if (user.FailedLoginAttempts >= 3)
                {
                    user.IsActive = false;

                    await AddSecurityLog(
                        user.Username,
                        "Cont blocat automat",
                        "Contul a fost blocat automat după 3 încercări eșuate de autentificare.",
                        "Ridicat"
                    );
                }

                await context.SaveChangesAsync();

                ModelState.AddModelError(string.Empty, "Datele de autentificare sunt incorecte.");
                return View(model);
            }

            user.FailedLoginAttempts = 0;
            user.LastFailedLoginAt = null;

            await context.SaveChangesAsync();

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim("FullName", user.FullName)
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            await AddSecurityLog(
                user.Username,
                "Login reușit",
                "Utilizatorul s-a autentificat cu succes în aplicație.",
                "Scăzut"
            );

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usernameExists = await context.AppUsers.AnyAsync(user => user.Username == model.Username);
            var emailExists = await context.AppUsers.AnyAsync(user => user.Email == model.Email);

            if (usernameExists)
            {
                ModelState.AddModelError(nameof(model.Username), "Acest nume de utilizator este deja folosit.");
                return View(model);
            }

            if (emailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Acest email este deja folosit.");
                return View(model);
            }

            var hasExistingUsers = await context.AppUsers.AnyAsync();

            var user = new AppUser
            {
                FullName = model.FullName,
                Username = model.Username,
                Email = model.Email,
                PasswordHash = passwordService.HashPassword(model.Password),
                Role = hasExistingUsers ? "User" : "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.AppUsers.Add(user);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                user.Username,
                "Cont creat",
                "A fost creat un cont nou de utilizator.",
                "Scăzut"
            );

            return RedirectToAction(nameof(Login));
        }

        public async Task<IActionResult> Logout()
        {
            var username = User.Identity?.Name ?? "unknown";

            await AddSecurityLog(
                username,
                "Logout",
                "Utilizatorul s-a deconectat din aplicație.",
                "Scăzut"
            );

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        private async Task AddSecurityLog(string username, string eventType, string description, string riskLevel)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "local";

            var log = new SecurityLog
            {
                Username = username,
                EventType = eventType,
                Description = description,
                IpAddress = ipAddress,
                RiskLevel = riskLevel,
                CreatedAt = DateTime.Now
            };

            context.SecurityLogs.Add(log);
            await context.SaveChangesAsync();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}