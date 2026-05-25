using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Capitulo5_3381027.Data;
using Capitulo5_3381027.Models;

namespace Capitulo5_3381027.Pages.Oficinas
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo5_3381027.Data.Capitulo5_3381027Context _context;

        public IndexModel(Capitulo5_3381027.Data.Capitulo5_3381027Context context)
        {
            _context = context;
        }

        public IList<Oficina> Oficina { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Oficina = await _context.Oficina.ToListAsync();
        }
    }
}
