using Blaga_Antonia_Lab2.Data;
using Blaga_Antonia_Lab2.Models;
using Blaga_Antonia_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.CodeModifier.CodeChange;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blaga_Antonia_Lab2.Pages.Books
{
   [Authorize(Roles = "Admin")]
    public class EditModel : BookCategoriesPageModel
    { 
        private readonly Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context _context;

        public EditModel(Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } 

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);
            if ( Book == null)
            {
                return NotFound();
            }

            PopulateAssignedCategoryData(_context, Book);
            var autoriCombinati = _context.Author.Select(a => new
            {
                ID = a.ID,
                FullName = a.FirstName + " " + a.LastName
            })
               .OrderBy(a => a.FullName);

            ViewData["AuthorID"] = new SelectList(autoriCombinati, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
            return Page();
        }


        

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null) 
            { 
                return NotFound();
            } 


            
            
        var bookToUpdate = await _context.Book 
                .Include(i => i.Publisher)
                .Include(i => i.Author)
                .Include(i => i.BookCategories)  
                .ThenInclude(i => i.Category) 
                .FirstOrDefaultAsync(s => s.ID == id);  
            if (bookToUpdate == null)  
            {  
                return NotFound();     
            }

            if (await TryUpdateModelAsync<Book>(
                bookToUpdate,
                "Book",
                i => i.Title,
                i => i.AuthorID, 
                i => i.Price,
                i => i.PublishingDate,
                i => i.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            UpdateBookCategories(_context, selectedCategories, bookToUpdate); 
            PopulateAssignedCategoryData(_context, bookToUpdate);
            return Page();
        }
    }
}




