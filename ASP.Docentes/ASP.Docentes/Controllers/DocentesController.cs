using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASP.Docentes.Data;
using ASP.Docentes.Models;

namespace ASP.Docentes.Controllers
{
    public class DocentesController : Controller
    {
        private readonly AppDbContext _context;

        public DocentesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Docentes
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Docentes.Include(d => d.Aula);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Docentes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes
                .Include(d => d.Aula)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (docente == null)
            {
                return NotFound();
            }

            return View(docente);
        }

        // GET: Docentes/Create
        // GET: Vista de creación
        public IActionResult Create()
        {
            ViewBag.AulaId = new SelectList(_context.Aulas, "ID", "NumeroAula");
            return View();
        }

        // POST: Recibe datos del formulario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Docente modelo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(modelo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Si algo falla, volvemos a cargar el SelectList
            ViewBag.AulaId = new SelectList(_context.Aulas, "ID", "NumeroAula", modelo.AulaId);
            return View(modelo);
        }

        // GET: Docentes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes.FindAsync(id);
            if (docente == null)
            {
                return NotFound();
            }
            ViewData["AulaId"] = new SelectList(_context.Aulas, "ID", "NumeroAula", docente.AulaId);
            return View(docente);
        }

        // POST: Docentes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Nombre,Correo,Facultad,AulaId")] Docente docente)
        {
            if (id != docente.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(docente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocenteExists(docente.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AulaId"] = new SelectList(_context.Aulas, "ID", "NumeroAula", docente.AulaId);
            return View(docente);
        }

        // GET: Docentes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes
                .Include(d => d.Aula)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (docente == null)
            {
                return NotFound();
            }

            return View(docente);
        }

        // POST: Docentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var docente = await _context.Docentes.FindAsync(id);
            if (docente != null)
            {
                _context.Docentes.Remove(docente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.ID == id);
        }
    }
}
