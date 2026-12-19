namespace CampusLoop.DTOs;

public record CreateUserRequest(
    string Username,
    string PasswordHash
);

public record CreateUserResponse(Guid Id, string Username, string Role, DateTime CreatedAt);