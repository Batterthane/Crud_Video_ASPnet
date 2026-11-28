using CrudUsuarios.Data;
using CrudUsuarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudUsuarios.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _db;
    public UsuarioController(AppDbContext db) => _db = db;

    // LEER
    public IActionResult Index() => View(_db.Listar());

    // CREAR
    public IActionResult Crear() => View();

    [HttpPost]
    public IActionResult Crear(Usuario u)
    {
        if (!ModelState.IsValid) return View(u);
        _db.Crear(u);
        return RedirectToAction(nameof(Index));
    }

    // ACTUALIZAR
    public IActionResult Actualizar(int id)
    {
        var u = _db.Obtener(id);
        return u == null ? NotFound() : View(u);
    }

    [HttpPost]
    public IActionResult Actualizar(Usuario u)
    {
        if (!ModelState.IsValid) return View(u);
        _db.Actualizar(u);
        return RedirectToAction(nameof(Index));
    }

    // ELIMINAR
    public IActionResult Eliminar(int id)
    {
        var u = _db.Obtener(id);
        return u == null ? NotFound() : View(u);
    }

    [HttpPost, ActionName("Eliminar")]
    public IActionResult EliminarConfirmado(int id)
    {
        _db.Eliminar(id);
        return RedirectToAction(nameof(Index));
    }
}
