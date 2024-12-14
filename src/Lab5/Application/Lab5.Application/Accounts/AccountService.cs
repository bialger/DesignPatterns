using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;

namespace Lab5.Application.Accounts;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IHistoryRepository _historyRepository;
    private readonly ICurrentAccountService _currentAccountService;

    public AccountService(
        IAccountRepository accountRepository,
        IHistoryRepository historyRepository,
        ICurrentAccountService currentAccountService)
    {
        _accountRepository = accountRepository;
        _historyRepository = historyRepository;
        _currentAccountService = currentAccountService;
    }

    public AccountLoginResult Login(long accountId, int pin)
    {
        if (_accountRepository.TryAuthenticate(accountId, pin) is false)
        {
            return new AccountLoginResult.Failure();
        }

        double? balance = _accountRepository.FindBalanceById(accountId);

        if (balance is null)
        {
            return new AccountLoginResult.Failure();
        }

        _currentAccountService.CurrentAccount = new Account(accountId, pin, balance.Value);

        return new AccountLoginResult.Success();
    }

    public void Logout()
    {
        _currentAccountService.CurrentAccount = null;
    }

    public AccountTransactionResult Deposit(double amount)
    {
        if (_currentAccountService.CurrentAccount is null)
        {
            return new AccountTransactionResult.AccessDenied();
        }

        if (amount <= 0)
        {
            return new AccountTransactionResult.InvalidAmount();
        }

        _currentAccountService.CurrentAccount = _currentAccountService.CurrentAccount with
        {
            Balance = _currentAccountService.CurrentAccount.Balance + amount,
        };

        _accountRepository.UpdateBalanceById(
            _currentAccountService.CurrentAccount.Id,
            _currentAccountService.CurrentAccount.Balance);

        SaveOperation(new AccountOperation(
            _currentAccountService.CurrentAccount.Id,
            AccountOperationType.Deposit,
            amount));

        return new AccountTransactionResult.Success();
    }

    public AccountTransactionResult Withdraw(double amount)
    {
        if (_currentAccountService.CurrentAccount is null)
        {
            return new AccountTransactionResult.AccessDenied();
        }

        if (amount <= 0)
        {
            return new AccountTransactionResult.InvalidAmount();
        }

        if (_currentAccountService.CurrentAccount.Balance < amount)
        {
            return new AccountTransactionResult.InsufficientFunds();
        }

        _currentAccountService.CurrentAccount = _currentAccountService.CurrentAccount with
        {
            Balance = _currentAccountService.CurrentAccount.Balance - amount,
        };

        _accountRepository.UpdateBalanceById(
            _currentAccountService.CurrentAccount.Id,
            _currentAccountService.CurrentAccount.Balance);

        SaveOperation(new AccountOperation(
            _currentAccountService.CurrentAccount.Id,
            AccountOperationType.Withdraw,
            -amount));

        return new AccountTransactionResult.Success();
    }

    public BalanceViewResult ViewBalance()
    {
        if (_currentAccountService.CurrentAccount is null)
        {
            return new BalanceViewResult.AccessDenied();
        }

        SaveOperation(new AccountOperation(
            _currentAccountService.CurrentAccount.Id,
            AccountOperationType.ViewBalance,
            0));

        return new BalanceViewResult.Success(_currentAccountService.CurrentAccount.Balance);
    }

    public HistoryViewResult ViewHistory()
    {
        if (_currentAccountService.CurrentAccount is null)
        {
            return new HistoryViewResult.AccessDenied();
        }

        return new HistoryViewResult.Success(
            _historyRepository.FindOperationsByAccountId(_currentAccountService.CurrentAccount.Id));
    }

    private void SaveOperation(AccountOperation operation)
    {
        _historyRepository.AddOperation(operation);
    }
}