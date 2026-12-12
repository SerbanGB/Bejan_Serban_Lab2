using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bejan_Serban_Lab2.Pages.Members
{
    public class DetailsModel : PageModel
    {
        private readonly Bejan_Serban_Lab2Context _context;

        public DetailsModel(Bejan_Serban_Lab2Context context)
        {
            _context = context;
        }

        public Bejan_Serban_Lab2.Models.Member Member { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Member.FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }
            Member = member;
            return Page();
        }
    }
}