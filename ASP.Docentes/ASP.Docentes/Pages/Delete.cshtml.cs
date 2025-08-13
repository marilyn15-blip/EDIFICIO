using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASP.Docentes.Data;
using ASP.Docentes.Models;

namespace ASP.Docentes.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly ASP.Docentes.Data.AppDbContext _context;

        public DeleteModel(ASP.Docentes.Data.AppDbContext context)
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

            var docente = await _context.Docentes.FirstOrDefaultAsync(m => m.ID == id);

            if (docente == null)
            {
                return NotFound();
            }
            else
            {
                Docente = docente;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes.FindAsync(id);
            if (docente != null)
            {
                Docente = docente;
                _context.Docentes.Remove(Docente);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
