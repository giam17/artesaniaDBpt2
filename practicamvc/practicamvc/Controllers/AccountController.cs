using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practicamvc.Data;
using practicamvc.Models;
using practicamvc.ViewModels;
using System.Security.Claims;

namespace practicamvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly ArtesaniasContext _context;
        public AccountController(ArtesaniasContext context) => _context = context;

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Email no registrado.");
                return View(model);
            }
            if (!usuario.EstaActivo)
            {
                ModelState.AddModelError(string.Empty, "Tu cuenta está desactivada. Contacta al administrador.");
                return View(model);
            }
            if (usuario.Password != model.Password)
            {
                ModelState.AddModelError(string.Empty, "Contraseña incorrecta.");
                return View(model);
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var props = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(2)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), props);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!model.EsMayorDeEdad()) ModelState.AddModelError("FechaNacimiento", "Debes ser mayor de 18 años.");
            if (model.FechaNacimiento > DateTime.Today) ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser futura.");

            if (!ModelState.IsValid) return View(model);

            var usuario = new UsuarioModel
            {
                NombreCompleto = model.NombreCompleto,
                Email = model.Email,
                Password = model.Password,
                FechaNacimiento = model.FechaNacimiento,
                Rol = "Cliente",
                FechaRegistro = DateTime.Now,
                EstaActivo = true
            };

            _context.Add(usuario);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Registro exitoso. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckEmailUnicoRegistro(string email)
        {
            var existe = await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == email.ToLower());
            return existe ? Json($"El email '{email}' ya está registrado.") : Json(true);
        }
    }
}
