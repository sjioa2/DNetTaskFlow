using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Models;
using TaskFlow.Application.Features.Users.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Users.CreateUser;

public sealed class CreateUserHandler(IAppDbContext dbContext, IPasswordHasher passwordHasher)
{
    public async Task<Result<UserResponse>> HandleAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var existingUser = await dbContext.UserEmailExistsAsync(normalizedEmail, cancellationToken);
        if (existingUser)
        {
            return Result<UserResponse>.Failure("A user with this email already exists.");
        }

        var user = User.Create(
            command.Email,
            command.DisplayName,
            passwordHasher.Hash(command.Password));

        dbContext.AddUser(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<UserResponse>.Success(new UserResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.Status.ToString(),
            user.Metadata.CreatedAt));
    }
}
