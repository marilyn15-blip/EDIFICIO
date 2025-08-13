using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASP.Docentes.Data;
using ASP.Docentes.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.Docentes.Pages
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Docente Docente { get; set; }

        public SelectList AulasSelect { get; set; }
        

        public async Task<IActionResult> OnGetAsync()
        {
            AulasSelect = new SelectList(await _context.Aulas.ToListAsync(), "ID", "NumeroAula");
           return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Docentes.Add(Docente);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}

