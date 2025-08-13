using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASP.Docentes.Data;
using ASP.Docentes.Models;

namespace ASP.Docentes.Pages
{
    public class EditModel : PageModel
    {
        private readonly ASP.Docentes.Data.AppDbContext _context;

        public EditModel(ASP.Docentes.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Docente Docente { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente =  await _context.Docentes.FirstOrDefaultAsync(m => m.ID == id);
            if (docente == null)
            {
                return NotFound();
            }
            Docente = docente;
           ViewData["AulaId"] = new SelectList(_context.Aulas, "ID", "ID");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Docente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocenteExists(Docente.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.ID == id);
        }
    }
}
