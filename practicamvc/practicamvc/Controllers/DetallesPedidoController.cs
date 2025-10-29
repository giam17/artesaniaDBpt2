using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using practicamvc.Data;
using practicamvc.Models;

namespace practicamvc.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class DetallesPedidoController : Controller
    {
        private readonly ArtesaniasContext _context;
        public DetallesPedidoController(ArtesaniasContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var data = await _context.DetallesPedido
                .Include(d => d.Pedido).ThenInclude(p => p.Cliente)
                .Include(d => d.Producto)
                .ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var detalle = await _context.DetallesPedido
                .Include(d => d.Pedido).ThenInclude(p => p.Cliente)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            return detalle is null ? NotFound() : View(detalle);
        }

        public IActionResult Create()
        {
            SetCombos();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdPedido,IdProducto,Cantidad,PrecioUnitario")] DetallePedidoModel detalle)
        {
            if (!ModelState.IsValid)
            {
                SetCombos(detalle.IdPedido, detalle.IdProducto);
                return View(detalle);
            }
            _context.Add(detalle);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Detalle de pedido creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var detalle = await _context.DetallesPedido.FindAsync(id);
            if (detalle is null) return NotFound();
            SetCombos(detalle.IdPedido, detalle.IdProducto);
            return View(detalle);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdPedido,IdProducto,Cantidad,PrecioUnitario")] DetallePedidoModel detalle)
        {
            if (id != detalle.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                SetCombos(detalle.IdPedido, detalle.IdProducto);
                return View(detalle);
            }
            try
            {
                _context.Update(detalle);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Detalle de pedido actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.DetallesPedido.Any(e => e.Id == detalle.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var detalle = await _context.DetallesPedido
                .Include(d => d.Pedido)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            return detalle is null ? NotFound() : View(detalle);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalle = await _context.DetallesPedido.FindAsync(id);
            if (detalle != null)
            {
                _context.DetallesPedido.Remove(detalle);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Detalle de pedido eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void SetCombos(int? idPedido = null, int? idProducto = null)
        {
            ViewData["IdPedido"] = new SelectList(_context.Pedidos, "Id", "Id", idPedido);
            ViewData["IdProducto"] = new SelectList(_context.Productos, "Id", "Nombre", idProducto);
        }
    }
}
