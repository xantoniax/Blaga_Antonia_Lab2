using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Blaga_Antonia_Lab2.Models;

namespace Blaga_Antonia_Lab2.Data
{
    public class Blaga_Antonia_Lab2Context : DbContext
    {
        public Blaga_Antonia_Lab2Context (DbContextOptions<Blaga_Antonia_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Blaga_Antonia_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Blaga_Antonia_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; }
        public DbSet<Blaga_Antonia_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Blaga_Antonia_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Blaga_Antonia_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
