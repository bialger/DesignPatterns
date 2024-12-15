using Lab5.Application.Models.Results;

namespace Lab5.Application.Contracts.Accounts;

public interface IAccountService
{
    AccountLoginResult Login(long accountId, int pin);

    void Logout();

    AccountTransactionResult Deposit(double amount);

    AccountTransactionResult Withdraw(double amount);

    BalanceViewResult ViewBalance();

    HistoryViewResult ViewHistory();
}