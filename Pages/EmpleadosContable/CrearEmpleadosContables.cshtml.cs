using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Capitulo5_3381027.Data;
using Capitulo5_3381027.Models;

namespace Capitulo5_3381027.Pages.EmpleadosContable
{
    public class CrearEmpleadosContablesModel : PageModel
    {
        private readonly Capitulo5_3381027.Data.Capitulo5_3381027Context _context;

        public CrearEmpleadosContablesModel(Capitulo5_3381027.Data.Capitulo5_3381027Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public EmpleadosContables EmpleadosContables { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.EmpleadosContables.Add(EmpleadosContables);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
