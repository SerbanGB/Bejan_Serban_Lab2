using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bejan_Serban_Lab2.Pages.Borrowings
{
    public class CreateModel : PageModel
    {
        private readonly Bejan_Serban_Lab2Context _context;

        public CreateModel(Bejan_Serban_Lab2Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGet()
        {
            await LoadLists();
            return Page();
        }

        [BindProperty]
        public Bejan_Serban_Lab2.Models.Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadLists();
                return Page();
            }

            _context.Borrowing.Add(Borrowing);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadLists()
        {
            var books = await _context.Book.Include(b => b.Author).ToListAsync();
            var bookList = books.Select(x => new
            {
                x.ID,
                BookFullName = x.Title + " - " + x.Author?.LastName + " " + x.Author?.FirstName
            });

            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName");
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
        }
    }
}