using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace SafeVault.Pages;

[Authorize]
public class WelcomeModel : PageModel
{
    public string Message { get; set; } = string.Empty;

    public void OnGet()
    {
    }
}
