using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;

namespace PI_Project_domain;

public static class Dto2EntityMapping
{
    #region User

    public static User ToEntity(this UserCreateDto userDto)
    {
        return new User
        {
            Username = userDto.Username,
            Email = userDto.Email,
            PwdHash = userDto.PwdHash
        };
    }

    public static UserReturnDto ToDto(this User user)
    {
        return new UserReturnDto(user.Id, user.Username, user.Email, user.PwdHash);
    }

    #endregion
}