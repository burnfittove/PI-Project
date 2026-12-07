namespace PI_Project_domain.DTOs.User;

public record UserReturnDto(int Id, string Username, string Email, string PwdHash);