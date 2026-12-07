using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PI_Project_domain.Entities;

public class User : Base
{
    [Required]
    [MaxLength(50)]
    public string Username { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string PwdHash { get; set; }

    public override string ToString()
    {
        return base.ToString() + $"{Username};{Email};{PwdHash};";
    }
}