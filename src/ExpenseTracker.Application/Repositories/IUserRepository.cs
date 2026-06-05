using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(Guid id);

    Task CreateAsync(User user);
}