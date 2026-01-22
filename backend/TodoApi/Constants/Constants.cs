using Microsoft.IdentityModel.Tokens;

namespace TodoApi.Constants;

public static class ApiRoutes
{
    public const string ApiBase = "api/[controller]";
    
    public static class Auth
    {
        public const string Register = "register";
        public const string Login = "login";
    }
    
    public static class Todos
    {
        public const string GetById = "{id}";
    }
}

public static class ErrorMessages
{
    public const string UserAlreadyExists = "User already exists";
    public const string InvalidCredentials = "Invalid credentials";
    public const string TodoNotFound = "Todo not found";
    public const string UnauthorizedAccess = "Unauthorized access";
}

public static class ConfigurationKeys
{
    public const string DefaultConnection = "DefaultConnection";
    public const string JwtKey = "Jwt:Key";
    public const string JwtIssuer = "Jwt:Issuer";
    public const string JwtAudience = "Jwt:Audience";
}

public static class TokenSettings
{
    public const int ExpirationDays = 7;
    public const string SigningAlgorithm = SecurityAlgorithms.HmacSha256Signature;
    public const string DefaultUserId = "0";
}

public static class CorsPolicy
{
    public const string AllowAngularApp = "AllowAngularApp";
    public const string AngularOrigin = "http://localhost:4200";
}
