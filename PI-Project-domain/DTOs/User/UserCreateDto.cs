namespace PI_Project_domain.DTOs.User;

public record UserCreateDto(string Username, string PwdHash, string Email);