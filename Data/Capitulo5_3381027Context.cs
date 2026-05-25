using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Capitulo5_3381027.Models;

namespace Capitulo5_3381027.Data
{
    public class Capitulo5_3381027Context : DbContext
    {
        public Capitulo5_3381027Context (DbContextOptions<Capitulo5_3381027Context> options)
            : base(options)
        {
        }

        public DbSet<Capitulo5_3381027.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<Capitulo5_3381027.Models.Oficina> Oficina { get; set; } = default!;
        public DbSet<Capitulo5_3381027.Models.EmpleadoDeveloper> EmpleadoDeveloper { get; set; } = default!;
        public DbSet<Capitulo5_3381027.Models.EmpleadosContables> EmpleadosContables { get; set; } = default!;
    }
}
