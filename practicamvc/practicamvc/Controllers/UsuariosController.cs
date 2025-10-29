using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practicamvc.Data;
using practicamvc.Models;

namespace practicamvc.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly ArtesaniasContext _context;
        public UsuariosController(ArtesaniasContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .OrderByDescending(u => u.FechaRegistro)
                .ToListAsync();
            return View(usuarios);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            return usuario is null ? NotFound() : View(usuario);
        }

        public IActionResult Create()
        {
            var usuario = new UsuarioModel
            {
                FechaRegistro = DateTime.Now,
                EstaActivo = true,
                Rol = "Cliente"
            };
            return View(usuario);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreCompleto,Email,Password,Rol,FechaNacimiento,FechaRegistro,EstaActivo")] UsuarioModel usuario)
        {
            if (!usuario.EsMayorDeEdad()) ModelState.AddModelError("FechaNacimiento", "Debes ser mayor de 18 años para registrarte.");
            if (usuario.FechaNacimiento > DateTime.Today) ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser una fecha futura.");

            if (!ModelState.IsValid) return View(usuario);

            usuario.FechaRegistro = DateTime.Now;
            _context.Add(usuario);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Usuario '{usuario.NombreCompleto}' creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            return usuario is null ? NotFound() : View(usuario);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreCompleto,Email,Password,Rol,FechaNacimiento,FechaRegistro,EstaActivo")] UsuarioModel usuario)
        {
            if (id != usuario.Id) return NotFound();
            if (!usuario.EsMayorDeEdad()) ModelState.AddModelError("FechaNacimiento", "Debes ser mayor de 18 años.");
            if (usuario.FechaNacimiento > DateTime.Today) ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser una fecha futura.");

            if (!ModelState.IsValid) return View(usuario);

            try
            {
                _context.Update(usuario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Usuario '{usuario.NombreCompleto}' actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Usuarios.Any(e => e.Id == usuario.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            return usuario is null ? NotFound() : View(usuario);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Usuario '{usuario.NombreCompleto}' eliminado exitosamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckEmailUnico(string email, int id)
        {
            var existeEmail = await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != id);
            return existeEmail ? Json($"El email '{email}' ya esta registrado en el sistema.") : Json(true);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleEstado(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario is null) return NotFound();
            usuario.EstaActivo = !usuario.EstaActivo;
            _context.Update(usuario);
            await _context.SaveChangesAsync();
            var estado = usuario.EstaActivo ? "activado" : "desactivado";
            TempData["SuccessMessage"] = $"Usuario '{usuario.NombreCompleto}' {estado} exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> CambiarPassword(int? id)
        {
            if (id is null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            return usuario is null ? NotFound() : View(usuario);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(int id, string Password)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario is null) return NotFound();
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
            {
                ModelState.AddModelError("Password", "La contraseña debe tener al menos 6 caracteres.");
                return View(usuario);
            }
            usuario.Password = Password;
            _context.Update(usuario);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Contraseña actualizada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
