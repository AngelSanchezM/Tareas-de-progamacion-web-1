using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Data;
using TiendaWeb.Models;

namespace TiendaWeb.Controllers;

public class ProductoController : Controller
{
    private readonly TiendaContext _ctx;

    public ProductoController(TiendaContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index()
    {
        var productos = await _ctx.Productos
            .Include(p => p.Categoria)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
        return View(productos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var p = await _ctx.Productos
            .Include(x => x.Categoria)
            .FirstOrDefaultAsync(x => x.Id == id);
        return p == null ? NotFound() : View(p);
    }

    public async Task<IActionResult> Crear()
    {
        await CargarCategoriasAsync();
        return View();
    }

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(modelo.CategoriaId);
            return View(modelo);
        }
        _ctx.Productos.Add(modelo);
        await _ctx.SaveChangesAsync();
        TempData["Exito"] = $"'{modelo.Nombre}' creado.";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Editar(int id)
    {
        var p = await _ctx.Productos.FindAsync(id);
        if (p == null) return NotFound();
        await CargarCategoriasAsync(p.CategoriaId);
        return View(p);
    }

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Producto modelo)
    {
        if (id != modelo.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(modelo.CategoriaId);
            return View(modelo);
        }
        try
        {
            _ctx.Update(modelo);
            await _ctx.SaveChangesAsync();
            TempData["Exito"] = $"'{modelo.Nombre}' actualizado.";
            return RedirectToAction("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _ctx.Productos.AnyAsync(p => p.Id == id))
                return NotFound();
            throw;
        }
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var p = await _ctx.Productos
            .Include(x => x.Categoria)
            .FirstOrDefaultAsync(x => x.Id == id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Eliminar")][ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var p = await _ctx.Productos.FindAsync(id);
        if (p != null)
        {
            _ctx.Productos.Remove(p);
            await _ctx.SaveChangesAsync();
            TempData["Exito"] = $"'{p.Nombre}' eliminado.";
        }
        return RedirectToAction("Index");
    }

    private async Task CargarCategoriasAsync(int? seleccionado = null)
    {
        var cats = await _ctx.Categorias
            .OrderBy(c => c.Nombre).ToListAsync();
        ViewBag.Categorias = new SelectList(cats, "Id", "Nombre", seleccionado);
    }
}