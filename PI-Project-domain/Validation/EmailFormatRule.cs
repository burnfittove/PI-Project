using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;

namespace PI_Project_domain.Validation;

public class EmailFormatRule : IUserValidationRule
{
    public string? Validate(UserCreateDto user)
        => user.Email?.Contains('@') == true ? null : "Email nije ispravan.";
}