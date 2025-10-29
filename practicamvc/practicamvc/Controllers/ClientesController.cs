using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practicamvc.Data;
using practicamvc.Models;

namespace practicamvc.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class ClientesController : Controller
    {
        private readonly ArtesaniasContext _context;
        public ClientesController(ArtesaniasContext context) => _context = context;

        public async Task<IActionResult> Index(string? q)
        {
            var baseQuery = _context.Clientes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var n = q.Trim();
                baseQuery = baseQuery.Where(c =>
                    c.Nombre.Contains(n) ||
                    c.Email.Contains(n) ||
                    (c.Direccion ?? "").Contains(n) ||
                    c.Telefono.Contains(n));
            }
            ViewBag.Q = q;
            var data = await baseQuery.OrderBy(c => c.Nombre).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
            return cliente is null ? NotFound() : View(cliente);
        }

        public IActionResult Create() => View(new ClienteModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteModel cliente)
        {
            if (!ModelState.IsValid) return View(cliente);
            if (await _context.Clientes.AnyAsync(c => c.Email.ToUpper() == cliente.Email.ToUpper()))
            {
                ModelState.AddModelError(nameof(cliente.Email), "Ya existe un cliente con ese email.");
                return View(cliente);
            }
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cliente '{cliente.Nombre}' creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var cliente = await _context.Clientes.FindAsync(id);
            return cliente is null ? NotFound() : View(cliente);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteModel cliente)
        {
            if (id != cliente.Id) return NotFound();
            if (!ModelState.IsValid) return View(cliente);

            var emailDuplicado = await _context.Clientes.AnyAsync(c => c.Id != cliente.Id && c.Email.ToUpper() == cliente.Email.ToUpper());
            if (emailDuplicado)
            {
                ModelState.AddModelError(nameof(cliente.Email), "Ya existe otro cliente con ese email.");
                return View(cliente);
            }

            try
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Cliente '{cliente.Nombre}' actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Clientes.AnyAsync(e => e.Id == cliente.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id);
            return cliente is null ? NotFound() : View(cliente);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Cliente '{cliente.Nombre}' eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
