namespace PI_Project_domain.DTOs.User;

public record UserCreateDto(string Username, string Email, string PwdHash);