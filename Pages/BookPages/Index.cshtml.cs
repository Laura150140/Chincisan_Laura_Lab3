using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Chincisan_Laura_Lab2.Models;

namespace Chincisan_Laura_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Chincisan_Laura_Lab2Context _context;

    public IndexModel(Chincisan_Laura_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;

    public BookData BookD { get; set; } = default!;

    public int BookID { get; set; }

    public int CategoryID { get; set; }

    public SelectList AuthorsList { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public int? SelectedAuthorID { get; set; }

    public async Task OnGetAsync(int? id, int? categoryID)
    {
        // luam toti autorii din baza de date
        var authors = await _context.Authors
            .OrderBy(a => a.LastName)
            .ToListAsync();

        // pregatim lista pentru dropdown
        AuthorsList = new SelectList(
            authors.Select(a => new
            {
                a.ID,
                FullName = a.FirstName + " " + a.LastName
            }),
            "ID",
            "FullName"
        );

        BookD = new BookData();

        //luam cartile cu autorii, editurile si categoriile
        var books = _context.Book
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
            .AsNoTracking()
            .AsQueryable();

        // filtram cartile dupa autorul selectat
        if (SelectedAuthorID.HasValue)
        {
            books = books.Where(b => b.AuthorsID == SelectedAuthorID.Value);
        }

        BookD.Books = await books.OrderBy(b => b.Title).ToListAsync();

        //daca e selectata o carte luam si categoriile ei
        if (id != null)
        {
            BookID = id.Value;
            Book? book = BookD.Books
                .Where(i => i.ID == id.Value).SingleOrDefault();
            if (book != null)
            {
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}
