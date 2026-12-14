using Microsoft.AspNetCore.Mvc;
using PI_Project_domain;
using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;
using PI_Project.Security;

namespace PI_Project.Controllers;

public class RegistrationController(
    IUserRepository _userRepository,
    IEnumerable<IUserValidationRule> _rules,
    ILogger<RegistrationController> _logger) : Controller
{
    [HttpPost]
    [ActionName("Register")]
    public async Task<IActionResult> RegisterPost(
        string username, string email, string password,
        CancellationToken cancellationToken = default)
    {
        var user = new UserCreateDto(username, email, PasswordHashProvider.GetHash(password));

        var errors = _rules
            .Select(rule => rule.Validate(user))
            .Where(error => error != null)
            .ToList();

        if (errors.Count > 0)
        {
            ViewBag.Errors = errors;
            errors.ForEach(error => _logger.LogError(error));
            return View("Register");
        }

        await _userRepository.CreateAsync(user.ToEntity(), cancellationToken);
        _logger.LogInformation($"{DateTime.Now.ToLongDateString()}\tUser {user.Username}, {user.Email} created a new account with password.");
        return View("Register");
    }
}