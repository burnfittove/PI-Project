using Microsoft.AspNetCore.Mvc;
using PI_Project_domain;
using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;
using PI_Project.Security;

namespace PI_Project.Controllers;

public class RegistrationController(IUserRepository _userRepository) : Controller
{
    private readonly IUserRepository userRepository = _userRepository;
    
    [HttpPost]
    [ActionName("Register")]
    public IActionResult RegisterPost(string username, string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var pwdHash = PasswordHashProvider.GetHash(password);
        
        var user = new User
        {
            Username = username,
            Email = email,
            PwdHash = pwdHash
        };
        
        userRepository.CreateAsync(user, cancellationToken);
        return View();
    }
}