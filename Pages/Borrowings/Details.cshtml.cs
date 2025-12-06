using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sabo_Gabriel_Lab2REMAKE.Data;
using Sabo_Gabriel_Lab2REMAKE.Models;

namespace Sabo_Gabriel_Lab2REMAKE.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext _context;

        public DetailsModel(Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing
        .Include(b => b.Member)           // Aducem Membrul
        .Include(b => b.Book)             // Aducem Cartea
            .ThenInclude(b => b.Author)   // Aducem si Autorul Cartii
        .FirstOrDefaultAsync(m => m.ID == id);

            if (borrowing == null)
            {
                return NotFound();
            }
            else
            {
                Borrowing = borrowing;
            }
            return Page();
        }
    }
}
