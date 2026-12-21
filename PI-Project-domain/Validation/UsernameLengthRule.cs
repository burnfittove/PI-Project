using PI_Project_domain.Configuration;
using PI_Project_domain.DTOs.User;
using PI_Project_domain.Interfaces;

namespace PI_Project_domain.Validation;

/// <summary>
/// Pravilo koje granicu čita iz Singletona – jedno mjesto istine za postavke.
/// </summary>
public class UsernameLengthRule : IUserValidationRule
{
    public bool? Validate(UserCreateDto user)
    {
        var max = Konfiguracija.Instance.VrijednostInt("korisnickoIme.maxDuljina", 50);

        return user.Username?.Length > max;
    }
}