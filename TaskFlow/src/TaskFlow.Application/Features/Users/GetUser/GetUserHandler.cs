using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Models;
using TaskFlow.Application.Features.Users.DTOs;

namespace TaskFlow.Application.Features.Users.GetUser;

public sealed class GetUserHandler(IAppDbContext dbContext)
{
    public Task<Result<UserResponse>> HandleAsync(
        GetUserQuery query,
        CancellationToken cancellationToken = default)
    {
        var user = dbContext.Users.FirstOrDefault(item => item.Id == query.Id);
        if (user is null)
        {
            return Task.FromResult(Result<UserResponse>.Failure("User not found."));
        }

        var response = new UserResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.Status.ToString(),
            user.Metadata.CreatedAt);

        return Task.FromResult(Result<UserResponse>.Success(response));
    }
}
