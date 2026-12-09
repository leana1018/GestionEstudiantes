using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionEstudiantes.Data;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Controllers
{
    public class AsignaturasController : Controller
    {
        private readonly UniversidadContext _context;

        public AsignaturasController(UniversidadContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var asignaturas = _context.Asignaturas.Include(a => a.Docente);
            return View(await asignaturas.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var asignatura = await _context.Asignaturas
                .Include(a => a.Docente)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignatura == null) return NotFound();
            return View(asignatura);
        }

        public IActionResult Create()
        {
            ViewData["DocenteId"] = new SelectList(_context.Docentes, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Codigo,Creditos,DocenteId")] Asignatura asignatura)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asignatura);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DocenteId"] = new SelectList(_context.Docentes, "Id", "Nombre", asignatura.DocenteId);
            return View(asignatura);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asignatura = await _context.Asignaturas.FindAsync(id);
            if (asignatura == null) return NotFound();

            ViewData["DocenteId"] = new SelectList(_context.Docentes, "Id", "Nombre", asignatura.DocenteId);
            return View(asignatura);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Codigo,Creditos,DocenteId")] Asignatura asignatura)
        {
            if (id != asignatura.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asignatura);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Asignaturas.Any(e => e.Id == asignatura.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DocenteId"] = new SelectList(_context.Docentes, "Id", "Nombre", asignatura.DocenteId);
            return View(asignatura);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var asignatura = await _context.Asignaturas
                .Include(a => a.Docente)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignatura == null) return NotFound();
            return View(asignatura);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asignatura = await _context.Asignaturas.FindAsync(id);
            if (asignatura != null)
            {
                _context.Asignaturas.Remove(asignatura);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}