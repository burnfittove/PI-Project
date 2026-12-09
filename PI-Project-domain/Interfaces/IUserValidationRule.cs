using PI_Project_domain.Entities;

namespace PI_Project_domain.Interfaces;

public interface IUserValidationRule
{
    string? Validate(User user);
}