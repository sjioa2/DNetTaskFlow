using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Models;
using TaskFlow.Application.Features.Users.DTOs;

namespace TaskFlow.Application.Features.Users.GetUser;

public sealed class GetUserHandler(IAppDbContext dbContext)
{
    public async Task<Result<UserResponse>> HandleAsync(
        GetUserQuery query,
        CancellationToken cancellationToken = default)
    {
        var user = await dbContext.GetUserByIdAsync(query.Id, cancellationToken);
        if (user is null)
        {
            return Result<UserResponse>.Failure("User not found.");
        }

        var response = new UserResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.Status.ToString(),
            user.Metadata.CreatedAt);

        return Result<UserResponse>.Success(response);
    }
}
