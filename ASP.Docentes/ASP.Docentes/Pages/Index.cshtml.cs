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
    public class IndexModel : PageModel
    {
        private readonly ASP.Docentes.Data.AppDbContext _context;

        public IndexModel(ASP.Docentes.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Docente> Docente { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Docente = await _context.Docentes
                .Include(d => d.Aula).ToListAsync();
        }
    }
}
