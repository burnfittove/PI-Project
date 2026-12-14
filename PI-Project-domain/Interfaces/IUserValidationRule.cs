using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;

namespace PI_Project_domain.Interfaces;

public interface IUserValidationRule
{
    string? Validate(UserCreateDto user);
}