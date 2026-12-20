namespace TaskFlow.Application.Features.Users.CreateUser;

public sealed record CreateUserCommand(string Email, string DisplayName, string Password);
