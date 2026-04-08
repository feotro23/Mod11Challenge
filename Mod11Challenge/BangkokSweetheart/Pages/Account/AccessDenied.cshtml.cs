using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BangkokSweetheart.Pages.Account
{
    /// <summary>
    /// Shown when an authenticated user tries to access a page they
    /// don't have permission for (e.g., non-admin accessing /Sweets).
    /// </summary>
    public class AccessDeniedModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
