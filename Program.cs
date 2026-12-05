using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// Definition of middleware Pipeline

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseMiddleware<AuthenticationMiddleware>();

app.UseMiddleware<LoggingMiddleware>();

var users = new List<User>
{
    new() { Id = 1, Name = "Alice Johnson", Email = "alice@techhive.com" },
    new() { Id = 2, Name = "Bob Smith", Email = "bob@techhive.com" }
};

EmailAddressAttribute emailValidator = new();

string? ValidateUser(User user, EmailAddressAttribute validator)
{
    if (string.IsNullOrWhiteSpace(user.Name))
    {
        return "Name is required.";
    }

    if (string.IsNullOrWhiteSpace(user.Email))
    {
        return "Email is required.";
    }

    if (!validator.IsValid(user.Email))
    {
        return "Email format is invalid.";
    }

    return null;
}


// Endpoints section

// GET all users
app.MapGet("/users", () =>
{

    return Results.Ok(users);

});


// GET by ID
app.MapGet("/users/{id:int}", (int id) =>
{

    var user =
        users.FirstOrDefault(
            u => u.Id == id);

    return user is null
        ? Results.NotFound(
            $"User with Id {id} was not found.")
        : Results.Ok(user);

});


// POST create user
app.MapPost("/users", (User user) =>
{
    var validationError =
        ValidateUser(user, emailValidator);

    if (validationError is not null)
    {
        return Results.BadRequest(validationError);
    }

    user.Id = users.Any()
        ? users.Max(u => u.Id) + 1
        : 1;

    users.Add(user);

    return Results.Created(
        $"/users/{user.Id}",
        user);


});


// PUT update user
app.MapPut("/users/{id:int}",
(
    int id,
    User updatedUser
) =>
{

    var user =
        users.FirstOrDefault(
            u => u.Id == id);

    if (user is null)
    {
        return Results.NotFound(
            $"User with Id {id} was not found.");
    }

    var validationError =
        ValidateUser(
            updatedUser,
            emailValidator);

    if (validationError is not null)
    {
        return Results.BadRequest(
            validationError);
    }

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;

    return Results.Ok(user);

});


// DELETE user
app.MapDelete("/users/{id:int}", (int id) =>
{
    var user =
        users.FirstOrDefault(
            u => u.Id == id);

    if (user is null)
    {
        return Results.NotFound(
            $"User with Id {id} was not found.");
    }

    users.Remove(user);

    return Results.NoContent();

});

// Temporary addition for error handler testing
app.MapGet("/test-error", () =>
{
    throw new Exception("Test exception");
});

app.Run();