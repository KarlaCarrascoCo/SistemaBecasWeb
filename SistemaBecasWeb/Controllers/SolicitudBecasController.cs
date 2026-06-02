using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBecasWeb.Data;
using SistemaBecasWeb.Models;
using SistemaBecasWeb.Services;

namespace SistemaBecasWeb.Controllers
{
    public class SolicitudBecasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly BecaService _becaService;

        public SolicitudBecasController(
            AppDbContext context,
            BecaService becaService)
        {
            _context = context;
            _becaService = becaService;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            return View(await _context.SolicitudesBeca.ToListAsync());
        }

        // DETALLE
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var solicitud = await _context.SolicitudesBeca
                .FirstOrDefaultAsync(x => x.IdSolicitud == id);

            if (solicitud == null)
                return NotFound();

            return View(solicitud);
        }

        // CREAR
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SolicitudBeca solicitud)
        {
            if (ModelState.IsValid)
            {
                _becaService.EvaluarSolicitud(solicitud);

                _context.Add(solicitud);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(solicitud);
        }

        // EDITAR
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var solicitud = await _context.SolicitudesBeca.FindAsync(id);

            if (solicitud == null)
                return NotFound();

            return View(solicitud);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            SolicitudBeca solicitud)
        {
            if (id != solicitud.IdSolicitud)
                return NotFound();

            if (ModelState.IsValid)
            {
                _becaService.EvaluarSolicitud(solicitud);

                _context.Update(solicitud);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(solicitud);
        }

        // ELIMINAR
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var solicitud = await _context.SolicitudesBeca
                .FirstOrDefaultAsync(x => x.IdSolicitud == id);

            if (solicitud == null)
                return NotFound();

            return View(solicitud);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var solicitud = await _context.SolicitudesBeca.FindAsync(id);

            if (solicitud != null)
            {
                _context.SolicitudesBeca.Remove(solicitud);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}