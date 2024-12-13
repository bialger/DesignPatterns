using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Abstractions.Repositories;

public interface IAccountRepository
{
    Task<bool> TryAuthenticate(long accountId, int pin);

    Task<long> CreateAccount(int pin);

    Task UpdateBalance(long accountId, double amount);

    Task<double> GetBalance(long accountId);

    Task<Account?> FindAccountById(long accountId);
}