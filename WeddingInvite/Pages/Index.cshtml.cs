<<<<<<< HEAD
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeddingInvite.Models;
using WeddingInvite.Services;
=======
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
>>>>>>> 07d10d4 (feat: scaffold WeddingInvite project with Google Sheets NuGet)

namespace WeddingInvite.Pages;

public class IndexModel : PageModel
{
<<<<<<< HEAD
    private readonly IGoogleSheetsService _sheetsService;

    public IndexModel(IGoogleSheetsService sheetsService)
    {
        _sheetsService = sheetsService;
    }

    [BindProperty]
    public RsvpModel Rsvp { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _sheetsService.AppendRowAsync(Rsvp);
        return RedirectToPage("ThankYou", new { name = Rsvp.GuestName });
=======
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {

>>>>>>> 07d10d4 (feat: scaffold WeddingInvite project with Google Sheets NuGet)
    }
}
