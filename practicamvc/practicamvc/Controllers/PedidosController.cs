using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using practicamvc.Data;
using practicamvc.Models;

namespace practicamvc.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class PedidosController : Controller
    {
        private readonly ArtesaniasContext _context;
        public PedidosController(ArtesaniasContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();
            return View(pedidos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            return pedido is null ? NotFound() : View(pedido);
        }

        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaPedido,IdCliente,Estado,MontoTotal")] PedidoModel pedido)
        {
            if (!ModelState.IsValid)
            {
                ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Nombre", pedido.IdCliente);
                return View(pedido);
            }
            _context.Add(pedido);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Pedido creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido is null) return NotFound();
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Nombre", pedido.IdCliente);
            return View(pedido);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaPedido,IdCliente,Estado,MontoTotal")] PedidoModel pedido)
        {
            if (id != pedido.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Nombre", pedido.IdCliente);
                return View(pedido);
            }
            try
            {
                _context.Update(pedido);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Pedido actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Pedidos.Any(e => e.Id == pedido.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var pedido = await _context.Pedidos.Include(p => p.Cliente).FirstOrDefaultAsync(m => m.Id == id);
            return pedido is null ? NotFound() : View(pedido);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido != null)
            {
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Pedido eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
