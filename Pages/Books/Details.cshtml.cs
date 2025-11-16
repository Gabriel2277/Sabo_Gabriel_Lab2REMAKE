using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sabo_Gabriel_Lab2REMAKE.Data;
using Sabo_Gabriel_Lab2REMAKE.Models;

namespace Sabo_Gabriel_Lab2REMAKE.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext _context;

        public DetailsModel(Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
