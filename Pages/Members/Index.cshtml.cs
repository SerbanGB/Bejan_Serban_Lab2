using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bejan_Serban_Lab2.Pages.Members
{
    public class IndexModel : PageModel
    {
        private readonly Bejan_Serban_Lab2Context _context;

        public IndexModel(Bejan_Serban_Lab2Context context)
        {
            _context = context;
        }

        public IList<Bejan_Serban_Lab2.Models.Member> Member { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Member = await _context.Member.ToListAsync();
        }
    }
}