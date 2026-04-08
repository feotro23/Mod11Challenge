using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BangkokSweetheart.Pages.Account
{
    /// <summary>
    /// Login page — authenticates users using ASP.NET Core Identity.
    /// Demonstrates:
    ///   - InputModel pattern for form binding (separate from domain models)
    ///   - SignInManager for password-based authentication
    ///   - Redirect after successful login
    /// </summary>
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        /// <summary>
        /// Input model for the login form — separate from the IdentityUser
        /// to control exactly which fields are exposed in the form.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Please enter a valid email.")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Remember me")]
            public bool RememberMe { get; set; }
        }

        // Optional return URL after login
        public string? ReturnUrl { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        /// <summary>
        /// POST handler — attempts to sign in the user with provided credentials.
        /// </summary>
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Attempt sign-in using Identity's SignInManager
            var result = await _signInManager.PasswordSignInAsync(
                Input.Email,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true  // Lock account after too many failed attempts
            );

            if (result.Succeeded)
            {
                return LocalRedirect(returnUrl);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "Account locked out. Please try again in 5 minutes.");
            }
            else
            {
                ModelState.AddModelError(string.Empty,
                    "Invalid email or password. Please try again.");
            }

            return Page();
        }
    }
}
