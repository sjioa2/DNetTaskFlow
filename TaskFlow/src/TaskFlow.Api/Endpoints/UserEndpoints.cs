using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using TaskFlow.Application.Features.Users.CreateUser;
using TaskFlow.Application.Features.Users.DTOs;
using TaskFlow.Application.Features.Users.GetUser;

namespace TaskFlow.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/api/users").WithTags("Users");

        users.MapPost("/", async (
            CreateUserCommand command,
            CreateUserHandler handler,
            IValidator<CreateUserCommand> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new
                {
                    title = "Validation failed.",
                    errors = validation.Errors
                        .GroupBy(error => error.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.ErrorMessage).ToArray())
                });
            }

            var result = await handler.HandleAsync(command, cancellationToken);
            return result.IsSuccess
                ? Results.Created($"/api/users/{result.Value!.Id}", result.Value)
                : Results.Conflict(new { title = result.Error });
        })
        .WithName("CreateUser")
        .Produces<UserResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);

        users.MapGet("/{id:guid}", async (
            Guid id,
            GetUserHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(new GetUserQuery(id), cancellationToken);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { title = result.Error });
        })
        .WithName("GetUser")
        .Produces<UserResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);
    }
}
