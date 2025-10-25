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

        public IList<Book> Book { get;set; } = default!;
        [BindProperty(SupportsGet = true)]
        public string AuthorFilter { get; set; }

        public SelectList AuthorNames { get; set; }
        public async Task OnGetAsync()
        {
            
            IQueryable<string> authorQuery = from a in _context.Author
                                             orderby a.LastName
                                             select a.FullName; 

            AuthorNames = new SelectList(await authorQuery.Distinct().ToListAsync());


            var books = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) 
                .Select(b => b);

            
            if (!string.IsNullOrEmpty(AuthorFilter))
            {
                
                books = books.Where(s => s.Author.FullName == AuthorFilter);
            }

            
            Book = await books.ToListAsync();
           
        }
    }
}
