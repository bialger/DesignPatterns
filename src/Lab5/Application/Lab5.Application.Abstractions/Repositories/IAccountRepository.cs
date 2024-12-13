namespace Lab5.Application.Abstractions.Repositories;

public interface IAccountRepository
{
    bool TryAuthenticate(long accountId, int pin);

    long CreateAccount(int pin);

    void UpdateBalance(long accountId, double amount);

    double GetBalance(long accountId);
}