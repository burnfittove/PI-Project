using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;

namespace PI_Project_domain.Validation;

public class UsernameRequiredRule : IUserValidationRule
{
    public string? Validate(UserCreateDto user)
        => string.IsNullOrWhiteSpace(user.Username) ? "Korisničko ime je obavezno." : null;
}