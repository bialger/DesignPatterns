namespace Lab5.Application.Abstractions.Repositories;

public interface IAccountRepository
{
    bool TryAuthenticate(long accountId, int pin);

    long? CreateAccount(int pin);

    void UpdateBalanceById(long accountId, double amount);

    double? FindBalanceById(long accountId);
}