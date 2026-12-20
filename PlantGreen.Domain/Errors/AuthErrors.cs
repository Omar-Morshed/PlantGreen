using PlantGreen.Domain.Abstractions;

namespace PlantGreen.Domain.Errors;

public static class AuthErrors
{
    public static readonly Error DuplicateEmail =
        Error.Conflict("Auth.DuplicateEmail", "This email is already registered.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");
}