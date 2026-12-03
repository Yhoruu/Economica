using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    // DIP: el controlador recibe el contexto por inyeccion de dependencias.
    // No crea su propia conexion ni instancia ApplicationDbContext.
    public ProductosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: AsNoTracking evita seguimiento innecesario en una consulta de solo lectura.
    public async Task<IActionResult> Index(string? buscar)
    {
        var consulta = _context.Productos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            consulta = consulta.Where(p => p.Nombre.Contains(buscar));
        }

        ViewData["Buscar"] = buscar;
        var productos = await consulta
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        return View(productos);
    }

    // CREATE: muestra el formulario.
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // CREATE: valida y guarda de forma asincrona.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (!ModelState.IsValid)
            return View(producto);

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Producto registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // EDIT: carga el producto que se va a modificar.
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var producto = await _context.Productos.FindAsync(id);
        if (producto is null)
            return NotFound();

        return View(producto);
    }

    // EDIT: actualiza el registro existente.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Producto producto)
    {
        if (id != producto.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(producto);

        try
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ProductoExiste(producto.Id))
                return NotFound();

            throw;
        }

        TempData["Mensaje"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE: confirmacion visual antes de borrar.
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
            return NotFound();

        return View(producto);
    }

    // DELETE: la eliminacion se ejecuta solo mediante POST.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto is not null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Producto eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private Task<bool> ProductoExiste(int id)
    {
        return _context.Productos.AnyAsync(p => p.Id == id);
    }
}
