using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<TokenValidationMiddleware>();
app.UseMiddleware<LoggingMiddleware>();

// In-memory dictionary for demo
var users = new Dictionary<int, User>
{
    { 1, new User { Id = 1, Name = "Alice", Email = "alice@example.com" } },
    { 2, new User { Id = 2, Name = "Bob", Email = "bob@example.com" } }
};

app.MapGet("/error", () => { throw new Exception("Something went wrong!"); });

// GET: Retrieve all users with optional pagination
app.MapGet("/users", (int? page, int? pageSize) =>
{
    var pageNumber = page ?? 1;
    var size = pageSize ?? 10;

    var pagedUsers = users.Values
        .Skip((pageNumber - 1) * size)
        .Take(size)
        .ToList();

    return Results.Ok(pagedUsers);
});

// GET: Retrieve user by ID
app.MapGet("/users/{id}", (int id) =>
{
    return users.TryGetValue(id, out var user)
        ? Results.Ok(user)
        : Results.NotFound(new { message = $"User with ID {id} not found." });
});

// POST: Add a new user with validation
app.MapPost("/users", (User newUser) =>
{
    var validationResults = ValidateUser(newUser);
    if (validationResults.Any())
        return Results.BadRequest(new { errors = validationResults });

    int newId = users.Count > 0 ? users.Keys.Max() + 1 : 1;
    newUser.Id = newId;
    users[newId] = newUser;
    return Results.Created($"/users/{newId}", newUser);
});

// PUT: Update an existing user with validation
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    if (!users.ContainsKey(id))
        return Results.NotFound(new { message = $"User with ID {id} not found." });

    var validationResults = ValidateUser(updatedUser);
    if (validationResults.Any())
        return Results.BadRequest(new { errors = validationResults });

    updatedUser.Id = id;
    users[id] = updatedUser;
    return Results.NoContent();
});

// DELETE: Remove a user by ID
app.MapDelete("/users/{id}", (int id) =>
{
    if (!users.ContainsKey(id))
        return Results.NotFound(new { message = $"User with ID {id} not found." });

    users.Remove(id);
    return Results.NoContent();
});

app.Run();

// Validation helper
static List<string> ValidateUser(User user)
{
    var context = new ValidationContext(user);
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(user, context, results, true);
    return results.Select(r => r.ErrorMessage ?? "Validation error").ToList();
}

// User model with DataAnnotations
public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;
}
