using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sabo_Gabriel_Lab2REMAKE.Data;
using Sabo_Gabriel_Lab2REMAKE.Models;

namespace Sabo_Gabriel_Lab2REMAKE.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext _context;

        public EditModel(Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing =  await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            if (borrowing == null)
            {
                return NotFound();
            }
            Borrowing = borrowing;
            var bookList = _context.Book
         .Include(b => b.Author)
         .Select(x => new
         {
             x.ID,
             BookFullName = x.Title + " - " + x.Author.FullName
         });

            // Observa ca folosim "BookFullName" ca text de afisare
            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName");

            // 2. Pentru Membri folosim proprietatea "FullName" creata in clasa Member
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");

            // --- SFARSIT MODIFICARE ---

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}
