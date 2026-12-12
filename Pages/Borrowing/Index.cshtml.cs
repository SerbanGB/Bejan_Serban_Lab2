using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bejan_Serban_Lab2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly Bejan_Serban_Lab2Context _context;

        public IndexModel(Bejan_Serban_Lab2Context context)
        {
            _context = context;
        }

        public IList<Bejan_Serban_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                .ThenInclude(b => b.Author)
                .Include(b => b.Member)
                .ToListAsync();
        }
    }
}