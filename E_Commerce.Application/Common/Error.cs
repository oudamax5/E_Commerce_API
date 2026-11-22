
namespace E_Commerce.Application.Common;

public record Error(string Code , string Description, ErrorType ErrorType)
{
    public static Error Failure(string code = "General.Failure", string description = "General Failure has Occured")
        => new Error(code, description, ErrorType.Failure);

    public static Error Validation(string code = "General.Validation", string description = "General Validation has Occured")
        => new Error(code, description, ErrorType.Validation);
    public static Error NotFound(string code = "General.NotFound", string description = " Resource NotFound")
        => new Error(code, description, ErrorType.NotFound);
    public static Error Conflict(string code = "General.Conflict", string description = "General Conflict has Occured")
        => new Error(code, description, ErrorType.Conflict);
    public static Error UnAuthrized(string code = "General.UnAuthrized", string description = "Access Is Denied")
        => new Error(code, description, ErrorType.UnAuthrized);
    public static Error Forbidden(string code = "General.Forbidden", string description = "This Operation Is Forbidden")
        => new Error(code, description, ErrorType.Forbidden);
    public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "Credentials Is Valid")
        => new Error(code, description, ErrorType.InvalidCredentials);
}
public enum ErrorType
{
    Failure = 0, 
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    UnAuthrized = 4,
    Forbidden = 5,
    InvalidCredentials = 6,

}
