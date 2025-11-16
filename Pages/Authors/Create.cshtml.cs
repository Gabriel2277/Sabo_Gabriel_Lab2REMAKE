using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sabo_Gabriel_Lab2REMAKE.Data;
using Sabo_Gabriel_Lab2REMAKE.Models;

namespace Sabo_Gabriel_Lab2REMAKE.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext _context;

        public CreateModel(Sabo_Gabriel_Lab2REMAKE.Data.Sabo_Gabriel_Lab2REMAKEContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Author.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
