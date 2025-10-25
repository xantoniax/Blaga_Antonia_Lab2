using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Blaga_Antonia_Lab2.Data;
using Blaga_Antonia_Lab2.Models;

namespace Blaga_Antonia_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context _context;

        public IndexModel(Blaga_Antonia_Lab2.Data.Blaga_Antonia_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; }
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        [BindProperty(SupportsGet = true)]
        public string AuthorFilter { get; set; }

        public SelectList AuthorNames { get; set; }
        public async Task OnGetAsync(int? id, int? categoryID)
        { IQueryable<string> authorQuery = from a in _context.Author
                                             orderby a.LastName
                                             select a.FullName;

            AuthorNames = new SelectList(await authorQuery.Distinct().ToListAsync());


            BookD = new BookData();

            BookD.Books = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();


            if (!string.IsNullOrEmpty(AuthorFilter))
            {
                BookD.Books = BookD.Books
                    .Where(b => b.Author.FullName == AuthorFilter)
                    .ToList();
            }






            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books

                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}