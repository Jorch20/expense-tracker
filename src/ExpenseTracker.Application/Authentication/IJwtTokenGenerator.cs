namespace ExpenseTracker.Application.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid userId, string email);
}