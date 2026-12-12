using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SafeVault.Models;
using SafeVault.Repositories;
using SafeVault.Services;

namespace SafeVault.Pages;

public class IndexModel : PageModel
{
    private readonly IUserRepository _userRepository;
    private readonly AuthService _authService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IUserRepository userRepository,
        AuthService authService,
        ILogger<IndexModel> logger)
    {
        _userRepository = userRepository;
        _authService = authService;
        _logger = logger;
    }

    [BindProperty]
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(
        30,
        MinimumLength = 3,
        ErrorMessage = "Username must be between 3 and 30 characters.")]
    [RegularExpression(
        @"^[A-Za-z0-9_]+$",
        ErrorMessage = "Username can contain only ASCII letters, numbers, and underscores.")]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Email is required.")]
    [StringLength(
        254,
        ErrorMessage = "Email cannot be longer than 254 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(
        12,
        ErrorMessage = "Password must be at least 12 characters long.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? Message { get; set; }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var existingUser =
                await _userRepository.GetUserByUsernameAsync(
                    Username,
                    cancellationToken);

            if (existingUser != null)
            {
                Message =
                    "That username or email address is already registered.";

                return Page();
            }

            var passwordHash = _authService.HashPassword(Password);

            var user = new User
            {
                Username = Username,
                Email = Email,
                PasswordHash = passwordHash
            };

            await _userRepository.CreateUserAsync(
                user,
                cancellationToken);

            Message = "Registration successful!";
            return Page();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (SqlException exception)
            when (exception.Number is 2601 or 2627)
        {
            Message =
                "That username or email address is already registered.";

            return Page();
        }
        catch (SqlException exception)
        {
            _logger.LogError(
                exception,
                "Unexpected SQL Server error during user registration.");

            Message =
                "Registration could not be completed. Please try again later.";

            return Page();
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unexpected error during user registration.");

            Message =
                "Registration could not be completed. Please try again later.";

            return Page();
        }
    }
}
