using Microsoft.AspNetCore.Mvc;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;
using PI_Project.Security;

namespace PI_Project.Controllers;

public class RegistrationController(
    IUserRepository _userRepository,
    IEnumerable<IUserValidationRule> _rules) : Controller
{
    [HttpPost]
    [ActionName("Register")]
    public async Task<IActionResult> RegisterPost(
        string username, string email, string password,
        CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            PwdHash = PasswordHashProvider.GetHash(password ?? "")
        };

        var errors = _rules
            .Select(rule => rule.Validate(user))
            .Where(error => error != null)
            .ToList();

        if (errors.Count > 0)
        {
            ViewBag.Errors = errors;
            return View("Register");
        }

        await _userRepository.CreateAsync(user, cancellationToken);
        return View("Register");
    }
}