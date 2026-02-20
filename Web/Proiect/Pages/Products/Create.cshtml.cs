using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proiect.Data;
using Proiect.Models;

namespace Proiect.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly Proiect.Data.NutBuddiesContext _context;

        public CreateModel(Proiect.Data.NutBuddiesContext context)
        {
            _context = context;
        }

        private void PopulateCategoriesDropDownList(object? selectedCategory = null)
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", selectedCategory);
        }

        public IActionResult OnGet()
        {
            // Option A: do not allow product creation if there are no categories yet
            if (!_context.Categories.Any())
            {
                ModelState.AddModelError(string.Empty, "You must create at least one category before creating products.");
                PopulateCategoriesDropDownList();
                return Page();
            }

            PopulateCategoriesDropDownList();
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            // Extra safety: if somehow there are still no categories when posting, block creation
            if (!_context.Categories.Any())
            {
                ModelState.AddModelError(string.Empty, "You must create at least one category before creating products.");
                PopulateCategoriesDropDownList();
                return Page();
            }

            if (!ModelState.IsValid)
            {
                PopulateCategoriesDropDownList(Product?.CategoryId);
                return Page();
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
