using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sabo_Gabriel_Lab2REMAKE.Models;

namespace Sabo_Gabriel_Lab2REMAKE.Data
{
    public class Sabo_Gabriel_Lab2REMAKEContext : DbContext
    {
        public Sabo_Gabriel_Lab2REMAKEContext (DbContextOptions<Sabo_Gabriel_Lab2REMAKEContext> options)
            : base(options)
        {
        }

        public DbSet<Sabo_Gabriel_Lab2REMAKE.Models.Book> Book { get; set; } = default!;
        public DbSet<Sabo_Gabriel_Lab2REMAKE.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Sabo_Gabriel_Lab2REMAKE.Models.Category> Category { get; set; } = default!;
        public DbSet<Sabo_Gabriel_Lab2REMAKE.Models.Member> Member { get; set; } = default!;
        public DbSet<Sabo_Gabriel_Lab2REMAKE.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
