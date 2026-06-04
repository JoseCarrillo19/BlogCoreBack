namespace BlogCoreBack.Application.Abstractions.Security;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
    int GetRequiredUserId();
}
