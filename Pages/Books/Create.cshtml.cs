using Blaga_Antonia_Lab2.Data;
using Blaga_Antonia_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blaga_Antonia_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BookCategoriesPageModel 
    {  
        private readonly Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context _context;

        public CreateModel(Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            
            var autori = _context.Author.Select(a => new
                 {
                     ID = a.ID,
                     FullName = a.FirstName + " " + a.LastName
                 });
               ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Author, "ID", "FullName");

            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);


            Book = new Book();
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; }

        public async Task<IActionResult> OnPostAsync(string[] selectedCategories) 
        { 
            var newBook = new Book();
            if (selectedCategories != null) 
            { 
                newBook.BookCategories = new List<BookCategory>(); 
                foreach (var cat in selectedCategories) 
                { 
                    var catToAdd = new BookCategory 
                    { 
                        CategoryID = int.Parse(cat) 
                    }; 
                    newBook.BookCategories.Add(catToAdd); 
                } } 
            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync(); 
            return RedirectToPage("./Index"); }
 
        }
    }

